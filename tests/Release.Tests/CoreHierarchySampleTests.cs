using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class CoreHierarchySampleTests
{
    [Fact]
    public void CoreHierarchySampleRuns()
    {
        var output = CommandRunner.Run("dotnet",
            "run --project samples/Core.HierarchySample/Core.HierarchySample.csproj --configuration Release");

        Assert.Contains("Active path: Reviewing -> AuthorReview", output, StringComparison.Ordinal);
        Assert.Contains("History restored path: Reviewing -> LegalReview", output, StringComparison.Ordinal);
        Assert.Contains("Active snapshot:", output, StringComparison.Ordinal);
        Assert.Contains("Snapshot restored leaf:", output, StringComparison.Ordinal);
        Assert.Contains("Parallel regions:", output, StringComparison.Ordinal);
        Assert.Contains("Parallel active snapshot:", output, StringComparison.Ordinal);
        Assert.Contains("Parallel history restored regions:", output, StringComparison.Ordinal);
        Assert.Contains("Parallel history snapshots:", output, StringComparison.Ordinal);
    }
}