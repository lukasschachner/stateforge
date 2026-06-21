namespace StateForge.SourceGenerators.Tests;

public sealed class GeneratedDefinitionCachingTests
{
    [Fact]
    public void GeneratedDefinitionsExposeReusableCachedAccessorAndFactory()
    {
        var result = GeneratorTestHost.Run(TestSources.AttributeLifecycle);
        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("Lazy<global::StateForge.Core.Definitions.StateMachineDefinition",
            result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("Definition => __generatedDefinition.Value", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("CreateDefinition()", result.GeneratedSource, StringComparison.Ordinal);
    }
}