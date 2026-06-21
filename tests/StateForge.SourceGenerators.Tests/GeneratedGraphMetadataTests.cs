namespace StateForge.SourceGenerators.Tests;

public sealed class GeneratedGraphMetadataTests
{
    [Fact]
    public void GeneratedGraphIncludesRendererNeutralNodesAndEdges()
    {
        var result = GeneratorTestHost.Run(GeneratedErgonomicsTestSources.SimpleMachine);
        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("GeneratedGraph", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("node:S.A:terminal=false", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("node:S.B:terminal=true", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("edge:S.A:Transition:S.B", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain("Mermaid", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain("Graphviz", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain("PlantUML", result.GeneratedSource, StringComparison.Ordinal);
    }
}
