using StateForge.AspNetCore.Execution;

namespace StateForge.AspNetCore.Dtos;

/// <summary>Response body returned after dispatching an event.</summary>
public sealed record DispatchEventResponse<TState, TEvent>(bool Accepted, TEvent Event, string Outcome, ActiveStateSnapshotDto<TState>? From, ActiveStateSnapshotDto<TState>? To, DateTimeOffset TimestampUtc, IReadOnlyList<StateMachineHttpDiagnostic> Diagnostics);
