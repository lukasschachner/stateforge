using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Execution;

internal static class StateMachineHttpResultMapper
{
    public static IResult Missing(string entityId, string? instance = null) => Problem("https://stateforge.dev/problems/missing-entity", "Entity was not found.", StatusCodes.Status404NotFound, $"No state machine snapshot was found for entity '{entityId}'.", "MissingEntity", [], instance);
    public static IResult InvalidSnapshot(IEnumerable<StateMachineHttpDiagnostic> d, string? instance = null) => Problem("https://stateforge.dev/problems/invalid-snapshot", "Snapshot is not valid for the mapped definition.", StatusCodes.Status422UnprocessableEntity, "The loaded snapshot is incompatible with the mapped definition.", "InvalidSnapshot", d, instance);
    public static IResult Malformed(string detail, string? instance = null) => Problem("https://stateforge.dev/problems/malformed-request", "The request is malformed.", StatusCodes.Status400BadRequest, detail, "MalformedRequest", [], instance);
    public static IResult InvalidEvent(string detail, IEnumerable<StateMachineHttpDiagnostic> d, string? instance = null) => Problem("https://stateforge.dev/problems/invalid-event", "Event is not permitted for the current state.", StatusCodes.Status409Conflict, detail, "InvalidEvent", d, instance);
    public static IResult SaveConflict(IEnumerable<StateMachineHttpDiagnostic> d, string? instance = null) => Problem("https://stateforge.dev/problems/concurrency-conflict", "The state machine snapshot could not be saved because of a concurrency conflict.", StatusCodes.Status409Conflict, "The host save callback reported a concurrency conflict.", "ConcurrencyConflict", d, instance);
    public static IResult ValidationFailure(IEnumerable<StateMachineHttpDiagnostic> d, string? instance = null) => Problem("https://stateforge.dev/problems/validation-failure", "The state machine request failed validation.", StatusCodes.Status422UnprocessableEntity, "The host callback or runtime reported a validation failure.", "ValidationFailure", d, instance);
    public static IResult Failure(string category = "Failure", string? instance = null) => Problem("https://stateforge.dev/problems/runtime-failure", "The state machine request failed.", StatusCodes.Status500InternalServerError, "The state machine request could not be completed.", category, [], instance);

    public static IResult FromLoad<TState>(StateMachineHttpLoadResult<TState> load, string entityId, string? instance = null) => load.Status switch
    {
        StateMachineHttpLoadStatus.Missing => Missing(entityId, instance),
        StateMachineHttpLoadStatus.InvalidSnapshot => InvalidSnapshot(load.Diagnostics, instance),
        _ => Failure(load.Status.ToString(), instance)
    };

    public static IResult FromSave<TState>(StateMachineHttpSaveResult<TState> save, string? instance = null) => save.Status switch
    {
        StateMachineHttpSaveStatus.ConcurrencyConflict => SaveConflict(save.Diagnostics, instance),
        StateMachineHttpSaveStatus.ValidationFailure => ValidationFailure(save.Diagnostics, instance),
        _ => Failure(save.Status.ToString(), instance)
    };

    public static StateMachineHttpDiagnostic[] Diagnostics<TState, TEvent>(TransitionOutcome<TState, TEvent> outcome) => outcome.Diagnostics == null || string.IsNullOrWhiteSpace(outcome.Diagnostics.Summary) ? [] : [new StateMachineHttpDiagnostic(outcome.Category.ToString(), outcome.Diagnostics.Summary)];

    private static IResult Problem(string type, string title, int status, string detail, string category, IEnumerable<StateMachineHttpDiagnostic> diagnostics, string? instance)
    {
        var problem = new ProblemDetails { Type = type, Title = title, Status = status, Detail = detail, Instance = instance };
        problem.Extensions["category"] = category;
        problem.Extensions["diagnostics"] = diagnostics.Where(d => d.SafeToExpose).Select(d => new { d.Code, d.Message }).ToArray();
        return Results.Problem(problem);
    }
}
