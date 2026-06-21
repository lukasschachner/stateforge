namespace StateForge.AspNetCore.Dtos;

public sealed record StateMachineStateResponse<TState>(string EntityId, ActiveStateSnapshotDto<TState> Snapshot, string? Version);
public sealed record StateMachinePermittedEventsResponse<TState>(string EntityId, ActiveStateSnapshotDto<TState> Snapshot, IReadOnlyList<PermittedEventDto> Events);
public sealed record PermittedEventDto(string Event, string DisplayName);
public sealed record StateMachineDefinitionResponse<TState>(string DefinitionId, IReadOnlyList<TState> States, IReadOnlyList<string> Events, IReadOnlyList<TransitionDto<TState>> Transitions, IReadOnlyDictionary<string, object?> Metadata, IReadOnlyDictionary<string, bool> Capabilities);
public sealed record TransitionDto<TState>(TState SourceState, TState TargetState, string Event, string Kind);
public sealed record StateMachineGraphResponse<TState, TEvent>(IReadOnlyList<GraphNodeDto<TState>> Nodes, IReadOnlyList<GraphEdgeDto<TState>> Edges, IReadOnlyDictionary<string, object?> Metadata);
public sealed record GraphNodeDto<TState>(string Id, TState State, string Label, bool IsTerminal);
public sealed record GraphEdgeDto<TState>(string Id, string SourceNodeId, string TargetNodeId, TState SourceState, TState TargetState, string Event, string Label);
