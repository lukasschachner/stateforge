using StateForge.AspNetCore.DependencyInjection;
using StateForge.AspNetCore.Execution;
using StateForge.AspNetCore.Routing;
using StateForge.Core.Definitions;
using StateForge.Core.Execution;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddStateForgeAspNetCore();
var app = builder.Build();

var snapshots = new Dictionary<Guid, ActiveStateSnapshot<OrderState>>();
var definition = StateMachineDefinition<OrderState, OrderEvent>.Create(builder =>
{
    builder.State(OrderState.Draft).On(OrderEvent.Submit).GoTo(OrderState.Submitted);
    builder.State(OrderState.Draft).On(OrderEvent.Cancel).GoTo(OrderState.Cancelled);
    builder.State(OrderState.Submitted);
    builder.State(OrderState.Cancelled);
});

app.MapStateMachine<OrderState, OrderEvent, Guid>(
    "/orders/{orderId:guid}/state",
    definition,
    (orderId, _) => ValueTask.FromResult(snapshots.TryGetValue(orderId, out var snapshot) ? StateMachineHttpLoadResult<OrderState>.Loaded(snapshot) : StateMachineHttpLoadResult<OrderState>.Missing()),
    (orderId, save, _) => { snapshots[orderId] = save.Snapshot; return ValueTask.FromResult(StateMachineHttpSaveResult<OrderState>.Saved(save.Snapshot)); },
    options => { options.EntityIdRouteParameterName = "orderId"; options.DefinitionId = "orders"; });

await app.RunAsync().ConfigureAwait(false);

internal enum OrderState { Draft, Submitted, Cancelled }
internal enum OrderEvent { Submit, Cancel }
