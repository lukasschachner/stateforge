using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using StateForge.AspNetCore.Execution;
using StateForge.AspNetCore.Dtos;
using StateForge.Core.Definitions;

namespace StateForge.AspNetCore.Routing;

/// <summary>Minimal API route mapping extensions for StateForge state machines.</summary>
public static class StateMachineEndpointRouteBuilderExtensions
{
    /// <summary>Maps state, dispatch, permitted-events, definition, and graph endpoints for one reusable state machine definition.</summary>
    public static RouteGroupBuilder MapStateMachine<TState, TEvent, TEntityId>(
        this IEndpointRouteBuilder endpoints,
        string routePrefix,
        StateMachineDefinition<TState, TEvent> definition,
        Func<TEntityId, CancellationToken, ValueTask<StateMachineHttpLoadResult<TState>>> loadSnapshotAsync,
        Func<TEntityId, StateMachineHttpSaveRequest<TState, TEvent>, CancellationToken, ValueTask<StateMachineHttpSaveResult<TState>>> saveSnapshotAsync,
        Action<StateMachineEndpointOptions<TState, TEvent, TEntityId>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(loadSnapshotAsync);
        ArgumentNullException.ThrowIfNull(saveSnapshotAsync);

        var options = new StateMachineEndpointOptions<TState, TEvent, TEntityId>();
        configure?.Invoke(options);
        var group = endpoints.MapGroup(routePrefix);

        group.MapGet("", (Delegate)((HttpContext http) => StateMachineHttpHandlers.GetStateAsync<TState, TEvent, TEntityId>(http, options.EntityIdRouteParameterName, loadSnapshotAsync))).WithName($"{options.DefinitionId}.state");
        group.MapGet("permitted-events", (Delegate)((HttpContext http) => StateMachineHttpHandlers.GetPermittedEventsAsync<TState, TEvent, TEntityId>(http, options.EntityIdRouteParameterName, definition, loadSnapshotAsync))).WithName($"{options.DefinitionId}.permitted-events");
        group.MapPost("events", (Delegate)((HttpContext http, IStateMachineHttpClock clock) => StateMachineHttpHandlers.DispatchAsync<TState, TEvent, TEntityId>(http, options.EntityIdRouteParameterName, definition, loadSnapshotAsync, saveSnapshotAsync, clock))).WithName($"{options.DefinitionId}.dispatch");

        if (options.MapDefinitionEndpoints)
        {
            var discoveryPrefix = ResolveDiscoveryPrefix(routePrefix);
            endpoints.MapGet($"{discoveryPrefix}/definition", () => Results.Ok(StateMachineDtoMapper.ToDefinitionDto(options.DefinitionId, definition))).WithName($"{options.DefinitionId}.definition");
            endpoints.MapGet($"{discoveryPrefix}/graph", () =>
            {
                var export = definition.ExportGraph();
                return export.Graph is null ? StateMachineHttpResultMapper.ValidationFailure([], null) : Results.Ok(StateMachineDtoMapper.ToGraphDto(export.Graph));
            }).WithName($"{options.DefinitionId}.graph");
        }

        return group;
    }

    private static string ResolveDiscoveryPrefix(string routePrefix)
    {
        var parameterStart = routePrefix.IndexOf("/{", StringComparison.Ordinal);
        if (parameterStart >= 0) return routePrefix[..parameterStart].TrimEnd('/') + "/state-machine";
        return routePrefix.TrimEnd('/') + "/definition";
    }
}
