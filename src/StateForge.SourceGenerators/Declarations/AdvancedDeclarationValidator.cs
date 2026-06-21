using StateForge.SourceGenerators.Diagnostics;

namespace StateForge.SourceGenerators.Declarations;

public static class AdvancedDeclarationValidator
{
    private const string KeySeparator = "\u001f";

    public static void Validate(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        ValidateHierarchy(declaration, reporter);
        ValidateHistory(declaration, reporter);
        ValidateRegions(declaration, reporter);
        ValidateMemberships(declaration, reporter);
        ValidateCompletions(declaration, reporter);
        ValidateRoleCombinations(declaration, reporter);
    }

    private static void ValidateHierarchy(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        var states = declaration.States.ToDictionary(s => s.IdentityKey, StringComparer.Ordinal);
        foreach (var state in declaration.States)
        {
            if (state.ParentStateKey is not null && !states.ContainsKey(state.ParentStateKey))
                reporter.Missing("state", state.ParentStateExpression ?? state.ParentStateKey,
                    state.ParentLocation ?? state.SourceLocation);

            if (state.InitialChildStateKey is not null)
            {
                if (!states.TryGetValue(state.InitialChildStateKey, out var child))
                {
                    reporter.Missing("state", state.InitialChildExpression ?? state.InitialChildStateKey,
                        state.InitialChildLocation ?? state.SourceLocation);
                }
                else if (child.ParentStateKey is not null && !string.Equals(child.ParentStateKey, state.IdentityKey, StringComparison.Ordinal))
                {
                    reporter.InvalidRoleCombination(state.Name,
                        "initial child must declare this state as its parent",
                        state.InitialChildLocation ?? state.SourceLocation);
                }
            }

            if (state.HistoryFallbackStateKey is not null)
            {
                if (!states.TryGetValue(state.HistoryFallbackStateKey, out var fallback))
                {
                    reporter.Missing("state", state.HistoryFallbackExpression ?? state.HistoryFallbackStateKey,
                        state.HistoryLocation ?? state.SourceLocation);
                }
                else if (fallback.ParentStateKey is not null && !string.Equals(fallback.ParentStateKey, state.IdentityKey, StringComparison.Ordinal))
                {
                    reporter.InvalidRoleCombination(state.Name,
                        "history fallback must be a child of the state declaring history",
                        state.HistoryLocation ?? state.SourceLocation);
                }
            }
        }

        foreach (var state in declaration.States)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var current = state;
            while (current.ParentStateKey is not null && states.TryGetValue(current.ParentStateKey, out var parent))
            {
                if (!seen.Add(current.IdentityKey) || string.Equals(parent.IdentityKey, state.IdentityKey, StringComparison.Ordinal))
                {
                    reporter.InvalidRoleCombination(state.Name, "hierarchy parent cycle detected",
                        state.ParentLocation ?? state.SourceLocation);
                    break;
                }

                current = parent;
            }
        }
    }

    private static void ValidateHistory(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        foreach (var state in declaration.States)
        {
            if (state.HistoryMode == DeclaredHistoryMode.Unsupported)
                reporter.UnsupportedHistory(state.Name, state.HistoryLocation ?? state.SourceLocation);

            if (state.HistoryMode != DeclaredHistoryMode.None && state.IsTerminal)
                reporter.InvalidRoleCombination(state.Name, "terminal states cannot also declare history",
                    state.HistoryLocation ?? state.SourceLocation);
        }
    }

    private static void ValidateRegions(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        var explicitRegions = declaration.Regions.Where(r => r.IsExplicit).GroupBy(r =>
            r.OwnerCompositeStateKey + KeySeparator + r.RegionName, StringComparer.Ordinal);
        foreach (var group in explicitRegions)
        {
            var regions = group.ToArray();
            if (regions.Length <= 1) continue;
            var first = regions[0];
            reporter.DuplicateRegion(first.OwnerCompositeExpression, first.RegionName, first.SourceLocation,
                regions.Skip(1).Select(r => r.SourceLocation));
        }

        foreach (var region in CanonicalRegions(declaration))
        {
            if (string.IsNullOrWhiteSpace(region.RegionName))
                reporter.InvalidRegion(region.OwnerCompositeExpression, region.RegionName, "region name must be non-empty",
                    region.SourceLocation);

            if (!declaration.ParallelComposites.Any(p => string.Equals(p.CompositeStateKey, region.OwnerCompositeStateKey, StringComparison.Ordinal)))
                reporter.UnknownRegionOwner(region.OwnerCompositeExpression, region.SourceLocation);

            if (region.InitialStateKey is null)
                reporter.MissingRegionalInitial(region.OwnerCompositeExpression, region.RegionName,
                    region.SourceLocation);
        }
    }

    private static void ValidateCompletions(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        var states = new HashSet<string>(declaration.States.Select(s => s.IdentityKey), StringComparer.Ordinal);
        foreach (var completion in declaration.CompletionDeclarations)
        {
            if (!states.Contains(completion.SourceStateKey))
                reporter.Missing("state", completion.SourceExpression, completion.SourceLocation);
            if (!states.Contains(completion.TargetStateKey))
                reporter.Missing("state", completion.TargetExpression, completion.SourceLocation);
        }

        foreach (var group in declaration.CompletionDeclarations.GroupBy(c => c.SourceStateKey, StringComparer.Ordinal)
                     .Where(g => g.Count() > 1))
        {
            var first = group.First();
            reporter.Ambiguous(first.SourceExpression, "completion", first.SourceLocation,
                group.Skip(1).Select(c => c.SourceLocation));
        }
    }

    private static void ValidateMemberships(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        var memberships = declaration.RegionMemberships;
        foreach (var group in memberships.GroupBy(m => m.OwnerCompositeStateKey + KeySeparator + m.StateKey,
                     StringComparer.Ordinal))
        {
            var regions = group.Select(m => m.RegionName).Distinct(StringComparer.Ordinal).ToArray();
            if (regions.Length <= 1) continue;
            var first = group.First();
            reporter.DuplicateRegionMembership(first.StateExpression, first.OwnerCompositeExpression,
                first.SourceLocation, group.Skip(1).Select(m => m.SourceLocation));
        }

        foreach (var membership in memberships.Where(m => m.IsTerminal))
        {
            var matchingMember = memberships.Any(m => !m.IsTerminal &&
string.Equals(m.OwnerCompositeStateKey, membership.OwnerCompositeStateKey, StringComparison.Ordinal) &&
string.Equals(m.RegionName, membership.RegionName, StringComparison.Ordinal) &&
string.Equals(m.StateKey, membership.StateKey, StringComparison.Ordinal));
            var matchingInitial = memberships.Any(m => m.IsInitial &&
string.Equals(m.OwnerCompositeStateKey, membership.OwnerCompositeStateKey, StringComparison.Ordinal) &&
string.Equals(m.RegionName, membership.RegionName, StringComparison.Ordinal) &&
string.Equals(m.StateKey, membership.StateKey, StringComparison.Ordinal));
            if (!matchingMember && !matchingInitial)
            {
                // A terminal-only membership is accepted as shorthand and normalized into the region.
                continue;
            }
        }
    }

    private static void ValidateRoleCombinations(MachineDeclaration declaration, DiagnosticReporter reporter)
    {
        foreach (var state in declaration.States)
        {
            if (state.IsTerminal && state.IsParallelComposite)
                reporter.InvalidRoleCombination(state.Name, "terminal states cannot be parallel composites",
                    state.SourceLocation);

            if (state.IsTerminal && state.InitialChildStateKey is not null)
                reporter.InvalidRoleCombination(state.Name, "terminal states cannot declare an initial child",
                    state.InitialChildLocation ?? state.SourceLocation);
        }
    }

    private static IEnumerable<RegionDeclaration> CanonicalRegions(MachineDeclaration declaration)
    {
        return declaration.Regions
            .GroupBy(r => r.OwnerCompositeStateKey + KeySeparator + r.RegionName, StringComparer.Ordinal)
            .Select(g => g.OrderBy(r => r.Order).First());
    }
}
