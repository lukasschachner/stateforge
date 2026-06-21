using System.Globalization;
using Microsoft.AspNetCore.Http;
using StateForge.AspNetCore.Dtos;
using StateForge.Core.Definitions;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Execution;

internal static class StateMachineHttpHandlers
{
    public static async Task<IResult> GetStateAsync<TState, TEvent, TEntityId>(HttpContext http, string idName, Func<TEntityId, CancellationToken, ValueTask<StateMachineHttpLoadResult<TState>>> load)
    {
        if (!Routing.StateMachineRouteValueBinder.TryBind(http.Request.RouteValues, idName, out TEntityId entityId)) return StateMachineHttpResultMapper.Malformed($"Route value '{idName}' could not be bound.", http.Request.Path);
        var entityIdText = Convert.ToString(entityId, CultureInfo.InvariantCulture) ?? string.Empty;
        var loaded = await load(entityId, http.RequestAborted).ConfigureAwait(false);
        if (loaded.Status != StateMachineHttpLoadStatus.Loaded || loaded.Snapshot is null) return StateMachineHttpResultMapper.FromLoad(loaded, entityIdText, http.Request.Path);
        return Results.Ok(new StateMachineStateResponse<TState>(entityIdText, StateMachineDtoMapper.ToDto(loaded.Snapshot), loaded.Version));
    }

    public static async Task<IResult> GetPermittedEventsAsync<TState, TEvent, TEntityId>(HttpContext http, string idName, StateMachineDefinition<TState, TEvent> definition, Func<TEntityId, CancellationToken, ValueTask<StateMachineHttpLoadResult<TState>>> load)
    {
        if (!Routing.StateMachineRouteValueBinder.TryBind(http.Request.RouteValues, idName, out TEntityId entityId)) return StateMachineHttpResultMapper.Malformed($"Route value '{idName}' could not be bound.", http.Request.Path);
        var entityIdText = Convert.ToString(entityId, CultureInfo.InvariantCulture) ?? string.Empty;
        var loaded = await load(entityId, http.RequestAborted).ConfigureAwait(false);
        if (loaded.Status != StateMachineHttpLoadStatus.Loaded || loaded.Snapshot is null) return StateMachineHttpResultMapper.FromLoad(loaded, entityIdText, http.Request.Path);
        StateMachineRuntime<TState, TEvent> runtime;
        try { runtime = definition.CreateRuntime(loaded.Snapshot); }
        catch { return StateMachineHttpResultMapper.InvalidSnapshot(loaded.Diagnostics, http.Request.Path); }
        await using (runtime.ConfigureAwait(false))
        {
            var events = await runtime.GetPermittedEventsAsync(http.RequestAborted).ConfigureAwait(false);
            var dto = events.Select(e => new PermittedEventDto(e.DisplayName, e.DisplayName)).OrderBy(e => e.DisplayName, StringComparer.Ordinal).ToArray();
            return Results.Ok(new StateMachinePermittedEventsResponse<TState>(entityIdText, StateMachineDtoMapper.ToDto(loaded.Snapshot), dto));
        }
    }

    public static async Task<IResult> DispatchAsync<TState, TEvent, TEntityId>(HttpContext http, string idName, StateMachineDefinition<TState, TEvent> definition, Func<TEntityId, CancellationToken, ValueTask<StateMachineHttpLoadResult<TState>>> load, Func<TEntityId, StateMachineHttpSaveRequest<TState, TEvent>, CancellationToken, ValueTask<StateMachineHttpSaveResult<TState>>> save, IStateMachineHttpClock clock)
    {
        if (!Routing.StateMachineRouteValueBinder.TryBind(http.Request.RouteValues, idName, out TEntityId entityId)) return StateMachineHttpResultMapper.Malformed($"Route value '{idName}' could not be bound.", http.Request.Path);
        var entityIdText = Convert.ToString(entityId, CultureInfo.InvariantCulture) ?? string.Empty;
        DispatchEventRequest<TEvent>? request;
        try { request = await http.Request.ReadFromJsonAsync<DispatchEventRequest<TEvent>>(cancellationToken: http.RequestAborted).ConfigureAwait(false); }
        catch { return StateMachineHttpResultMapper.Malformed("Request body could not be parsed.", http.Request.Path); }
        if (request is null || request.Event is null) return StateMachineHttpResultMapper.Malformed("Request body must include an event value.", http.Request.Path);
        var loaded = await load(entityId, http.RequestAborted).ConfigureAwait(false);
        if (loaded.Status != StateMachineHttpLoadStatus.Loaded || loaded.Snapshot is null) return StateMachineHttpResultMapper.FromLoad(loaded, entityIdText, http.Request.Path);
        StateMachineRuntime<TState, TEvent> runtime;
        try { runtime = definition.CreateRuntime(loaded.Snapshot); }
        catch { return StateMachineHttpResultMapper.InvalidSnapshot(loaded.Diagnostics, http.Request.Path); }
        await using (runtime.ConfigureAwait(false))
        {
            var outcome = await runtime.ApplyAsync(request.Event, http.RequestAborted).ConfigureAwait(false);
            var diagnostics = StateMachineHttpResultMapper.Diagnostics(outcome);
            if (!outcome.Committed || !outcome.IsSuccess) return StateMachineHttpResultMapper.InvalidEvent($"The event '{request.Event}' is not permitted for entity '{entityIdText}'.", diagnostics, http.Request.Path);
            var target = runtime.CaptureActiveStateSnapshot(loaded.Snapshot.DefinitionFingerprint);
            var metadata = request.Metadata?.ToDictionary(k => k.Key, v => (object?)v.Value, StringComparer.Ordinal) ?? new Dictionary<string, object?>(StringComparer.Ordinal);
            var saved = await save(entityId, new StateMachineHttpSaveRequest<TState, TEvent>(target, loaded.Version, request.Event, metadata), http.RequestAborted).ConfigureAwait(false);
            if (saved.Status != StateMachineHttpSaveStatus.Saved) return StateMachineHttpResultMapper.FromSave(saved, http.Request.Path);
            return Results.Ok(new DispatchEventResponse<TState, TEvent>(true, request.Event, outcome.Category.ToString(), StateMachineDtoMapper.ToDto(loaded.Snapshot), StateMachineDtoMapper.ToDto(saved.Snapshot ?? target), clock.UtcNow, diagnostics));
        }
    }
}
