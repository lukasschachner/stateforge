namespace StateForge.SourceGenerators.Tests;

public sealed class GeneratedMetadataContractTests
{
    [Fact]
    public void GeneratedMetadataIncludesStatesEventsTransitionsAndHelperStatus()
    {
        var result = GeneratorTestHost.Run(GeneratedErgonomicsTestSources.SimpleMachine);
        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("GeneratedMetadata", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("state:S.A:terminal=false", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("state:S.B:terminal=true", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("event:E.Go:kind=Value:helper=Generated:reason=None", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("transition:", result.GeneratedSource, StringComparison.Ordinal);
    }
}
