using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Execution;

/// <summary>Status returned by a host snapshot save callback.</summary>
public enum StateMachineHttpSaveStatus { Saved, ConcurrencyConflict, ValidationFailure, Failure }

/// <summary>Result returned by a host snapshot save callback.</summary>
public sealed class StateMachineHttpSaveResult<TState>
{
    private StateMachineHttpSaveResult(StateMachineHttpSaveStatus status, ActiveStateSnapshot<TState>? snapshot, string? version, IEnumerable<StateMachineHttpDiagnostic>? diagnostics)
    { Status = status; Snapshot = snapshot; Version = version; Diagnostics = (diagnostics ?? []).ToArray(); }
    public StateMachineHttpSaveStatus Status { get; }
    public ActiveStateSnapshot<TState>? Snapshot { get; }
    public string? Version { get; }
    public IReadOnlyList<StateMachineHttpDiagnostic> Diagnostics { get; }
    public static StateMachineHttpSaveResult<TState> Saved(ActiveStateSnapshot<TState> snapshot, string? version = null, IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpSaveStatus.Saved, snapshot, version, diagnostics);
    public static StateMachineHttpSaveResult<TState> ConcurrencyConflict(IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpSaveStatus.ConcurrencyConflict, null, null, diagnostics);
    public static StateMachineHttpSaveResult<TState> ValidationFailure(IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpSaveStatus.ValidationFailure, null, null, diagnostics);
    public static StateMachineHttpSaveResult<TState> Failure(IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpSaveStatus.Failure, null, null, diagnostics);
}
