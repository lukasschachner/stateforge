using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class GraphIntrospectionSampleTests
{
    [Fact]
    public void GraphIntrospectionSampleRuns()
    {
        var output = CommandRunner.Run("dotnet",
            "run --project samples/Graph.IntrospectionSample/Graph.IntrospectionSample.csproj --configuration Release");
        Assert.Contains("Graph introspection sample completed", output, StringComparison.Ordinal);
        Assert.Contains("Parallel region:", output, StringComparison.Ordinal);
        Assert.Contains("Parallel history definition:", output, StringComparison.Ordinal);
        Assert.Contains("Active parallel shape:", output, StringComparison.Ordinal);
        Assert.Contains("Active snapshot kind:", output, StringComparison.Ordinal);
        Assert.Contains("Introspection snapshot kind:", output, StringComparison.Ordinal);
        Assert.Contains("Recorded parallel history:", output, StringComparison.Ordinal);
    }
}