namespace StateForge.SourceGenerators.Tests;

public sealed class GeneratedEventHelperContractTests
{
    [Fact]
    public void SimpleValueEventsGenerateApplyHelpers()
    {
        var result = GeneratorTestHost.Run(GeneratedErgonomicsTestSources.SimpleMachine);
        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("ApplyE_GoAsync", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("runtime.ApplyAsync(E.Go, cancellationToken)", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("Definition.ApplyAsync(currentState, E.Go, cancellationToken)", result.GeneratedSource, StringComparison.Ordinal);
    }
}
