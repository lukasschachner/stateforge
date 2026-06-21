namespace StateForge.SourceGenerators.Tests;

public sealed class DslGenerationTests
{
    [Fact]
    public void CompactDslLifecycleGeneratesDefinition()
    {
        var result = GeneratorTestHost.Run(TestSources.DslLifecycle);
        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("DeclarationStyle\", \"CompactDsl", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains(".On(OrderEvent.Pay).GoTo(OrderState.Paid)", result.GeneratedSource, StringComparison.Ordinal);
    }

    [Fact]
    public void ExistingFlatDslDeclarationsKeepGeneratedDefinitionMembers()
    {
        var result = GeneratorTestHost.Run(TestSources.DslLifecycle);

        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("public static global::StateForge.Core.Definitions.StateMachineDefinition<global::OrderState, global::OrderEvent> Definition", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("public static global::StateForge.Core.Definitions.StateMachineDefinition<global::OrderState, global::OrderEvent> CreateDefinition()", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain("machine.ParallelComposite(", result.GeneratedSource, StringComparison.Ordinal);
    }

}
