namespace StateForge.SourceGenerators.Tests;

public sealed class AttributeGenerationTests
{
    [Fact]
    public void ValidAttributeDeclarationGeneratesDefinitionWithStatesTransitionsTerminalAndMetadata()
    {
        var result = GeneratorTestHost.Run(TestSources.AttributeLifecycle);
        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains(
            "public static global::StateForge.Core.Definitions.StateMachineDefinition<global::OrderState, global::OrderEvent> Definition",
            result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("machine.State(OrderState.Shipped).Terminal()", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains("machine.WithMetadata(\"owner\", \"sales\")", result.GeneratedSource, StringComparison.Ordinal);
        Assert.Contains(".On(OrderEvent.Pay).GoTo(OrderState.Paid)", result.GeneratedSource, StringComparison.Ordinal);
    }

    [Fact]
    public void ExistingFlatAttributeDeclarationsDoNotEmitAdvancedBuilderCalls()
    {
        var result = GeneratorTestHost.Run(TestSources.AttributeLifecycle);

        GeneratorTestHost.AssertCompiles(result);
        Assert.Contains("machine.State(OrderState.Created);", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain(".InitialChild(", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain(".ParallelComposite()", result.GeneratedSource, StringComparison.Ordinal);
        Assert.DoesNotContain("machine.ParallelComposite(", result.GeneratedSource, StringComparison.Ordinal);
    }

}
