using System.Globalization;
using StateForge.Core.Definitions;
using StateForge.Core.Execution;
using StateForge.Core.Introspection;

namespace StateForge.AspNetCore.Dtos;

internal static class StateMachineDtoMapper
{
    public static ActiveStateSnapshotDto<TState> ToDto<TState>(ActiveStateSnapshot<TState> snapshot) => new(
        snapshot.Kind.ToString(),
        snapshot.ActiveLeafState,
        snapshot.ActivePath?.StatesRootToLeaf.ToArray() ?? [],
        snapshot.OwningCompositeState,
        snapshot.RegionSnapshots.OrderBy(r => r.RegionId, StringComparer.Ordinal).Select(r => new ActiveRegionSnapshotDto<TState>(r.RegionId, r.RegionName, r.ActiveLeafState, r.ActivePath.StatesRootToLeaf.ToArray(), r.IsTerminal)).ToArray(),
        snapshot.Sequence,
        snapshot.DefinitionFingerprint);

    public static StateMachineDefinitionResponse<TState> ToDefinitionDto<TState, TEvent>(string definitionId, StateMachineDefinition<TState, TEvent> definition)
    {
        var i = definition.Introspect();
        return new StateMachineDefinitionResponse<TState>(definitionId,
            i.DeclaredStates.Select(s => s.Value).OrderBy(v => Convert.ToString(v, CultureInfo.InvariantCulture), StringComparer.Ordinal).ToArray(),
            i.DeclaredEvents.Select(e => e.DisplayName).OrderBy(v => v, StringComparer.Ordinal).ToArray(),
            i.DeclaredTransitions.Select(t => new TransitionDto<TState>(t.SourceState, t.TargetState, t.Event.DisplayName, t.Kind.ToString())).OrderBy(t => Convert.ToString(t.SourceState, CultureInfo.InvariantCulture), StringComparer.Ordinal).ThenBy(t => t.Event, StringComparer.Ordinal).ToArray(),
            new Dictionary<string, object?>(i.GraphMetadata, StringComparer.Ordinal),
            new Dictionary<string, bool>(StringComparer.Ordinal) { ["hierarchy"] = i.HasHierarchy, ["history"] = i.HasHistory, ["parallelRegions"] = i.HasParallelRegions, ["completionTransitions"] = i.DeclaredCompletionTransitions.Count > 0 });
    }

    public static StateMachineGraphResponse<TState, TEvent> ToGraphDto<TState, TEvent>(DefinitionGraph<TState, TEvent> graph) => new(
        graph.Nodes.OrderBy(n => n.Id, StringComparer.Ordinal).Select(n => new GraphNodeDto<TState>(n.Id, n.State, n.Label, n.IsTerminal)).ToArray(),
        graph.Edges.OrderBy(e => e.Id, StringComparer.Ordinal).Select(e => new GraphEdgeDto<TState>(e.Id, e.SourceNodeId, e.TargetNodeId, e.SourceState, e.TargetState, e.Event.DisplayName, e.Label)).ToArray(),
        new Dictionary<string, object?>(graph.Metadata, StringComparer.Ordinal));
}
