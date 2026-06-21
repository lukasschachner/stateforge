using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Execution;

/// <summary>Status returned by a host snapshot load callback.</summary>
public enum StateMachineHttpLoadStatus { Loaded, Missing, InvalidSnapshot, Failure }

/// <summary>Result returned by a host snapshot load callback.</summary>
public sealed class StateMachineHttpLoadResult<TState>
{
    private StateMachineHttpLoadResult(StateMachineHttpLoadStatus status, ActiveStateSnapshot<TState>? snapshot, string? version, IEnumerable<StateMachineHttpDiagnostic>? diagnostics)
    { Status = status; Snapshot = snapshot; Version = version; Diagnostics = (diagnostics ?? []).ToArray(); }
    public StateMachineHttpLoadStatus Status { get; }
    public ActiveStateSnapshot<TState>? Snapshot { get; }
    public string? Version { get; }
    public IReadOnlyList<StateMachineHttpDiagnostic> Diagnostics { get; }
    public static StateMachineHttpLoadResult<TState> Loaded(ActiveStateSnapshot<TState> snapshot, string? version = null, IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpLoadStatus.Loaded, snapshot, version, diagnostics);
    public static StateMachineHttpLoadResult<TState> Missing(IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpLoadStatus.Missing, null, null, diagnostics);
    public static StateMachineHttpLoadResult<TState> InvalidSnapshot(IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpLoadStatus.InvalidSnapshot, null, null, diagnostics);
    public static StateMachineHttpLoadResult<TState> Failure(IEnumerable<StateMachineHttpDiagnostic>? diagnostics = null) => new(StateMachineHttpLoadStatus.Failure, null, null, diagnostics);
}
