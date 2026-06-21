using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Execution;

/// <summary>Snapshot save request passed to host persistence callbacks after an accepted transition.</summary>
public sealed record StateMachineHttpSaveRequest<TState, TEvent>(
    ActiveStateSnapshot<TState> Snapshot,
    string? ExpectedVersion,
    TEvent Event,
    IReadOnlyDictionary<string, object?> Metadata);
