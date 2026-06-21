using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class PublicApiSnapshotGeneratorTests
{
    [Fact]
    public void SnapshotGenerationIsDeterministic()
    {
        var assembly = PackableProject.All.Single(p => string.Equals(p.Name, "Core", StringComparison.Ordinal)).MarkerType.Assembly;
        Assert.Equal(PublicApiSnapshotGenerator.Generate(assembly), PublicApiSnapshotGenerator.Generate(assembly));
    }

    [Fact]
    public void SnapshotExcludesInternalImplementationDetails()
    {
        var snapshot =
            PublicApiSnapshotGenerator.Generate(PackableProject.All.Single(p => string.Equals(p.Name, "Core", StringComparison.Ordinal)).MarkerType.Assembly);
        Assert.DoesNotContain("private", snapshot, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("StateForge.Core.Execution.TransitionExecutor", snapshot,
            StringComparison.Ordinal);
    }
}