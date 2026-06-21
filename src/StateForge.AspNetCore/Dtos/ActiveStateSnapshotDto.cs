namespace StateForge.AspNetCore.Dtos;

/// <summary>HTTP DTO for a complete active-state snapshot.</summary>
public sealed record ActiveStateSnapshotDto<TState>(string Kind, TState? ActiveState, IReadOnlyList<TState> ActivePath, TState? OwningCompositeState, IReadOnlyList<ActiveRegionSnapshotDto<TState>> Regions, long Sequence, string? DefinitionFingerprint);

/// <summary>HTTP DTO for one active region in a parallel snapshot.</summary>
public sealed record ActiveRegionSnapshotDto<TState>(string RegionId, string? RegionName, TState ActiveState, IReadOnlyList<TState> ActivePath, bool IsTerminal);
