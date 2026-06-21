namespace StateForge.AspNetCore.Routing;

/// <summary>Options for one mapped StateForge state machine route family.</summary>
public sealed class StateMachineEndpointOptions<TState, TEvent, TEntityId>
{
    public string EntityIdRouteParameterName { get; set; } = "id";
    public string DefinitionId { get; set; } = "state-machine";
    public string EndpointTag { get; set; } = "StateForge";
    public bool MapDefinitionEndpoints { get; set; } = true;
}
