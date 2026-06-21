using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using StateForge.AspNetCore.DependencyInjection;
using StateForge.AspNetCore.Execution;
using StateForge.AspNetCore.Routing;
using StateForge.Core.Definitions;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests.TestSupport;

internal enum OrderState { Draft, Submitted, Cancelled }
internal enum OrderEvent { Submit, Cancel }

internal sealed class AspNetCoreTestHost : IAsyncDisposable
{
    private readonly WebApplication _app;

    private AspNetCoreTestHost(WebApplication app, HttpClient client, Dictionary<Guid, ActiveStateSnapshot<OrderState>> snapshots)
    {
        _app = app;
        Client = client;
        Snapshots = snapshots;
    }

    public HttpClient Client { get; }
    public Dictionary<Guid, ActiveStateSnapshot<OrderState>> Snapshots { get; }

    public static Task<AspNetCoreTestHost> StartAsync() => StartAsync(null);

    public static async Task<AspNetCoreTestHost> StartAsync(Func<Guid, StateMachineHttpSaveRequest<OrderState, OrderEvent>, CancellationToken, ValueTask<StateMachineHttpSaveResult<OrderState>>>? saveOverride)
    {
        var snapshots = new Dictionary<Guid, ActiveStateSnapshot<OrderState>>();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddStateForgeAspNetCore();
        var app = builder.Build();
        app.MapStateMachine<OrderState, OrderEvent, Guid>(
            "/orders/{orderId:guid}/state",
            CreateOrderDefinition(),
            (orderId, _) => ValueTask.FromResult(snapshots.TryGetValue(orderId, out var snapshot)
                ? StateMachineHttpLoadResult<OrderState>.Loaded(snapshot, "v1")
                : StateMachineHttpLoadResult<OrderState>.Missing()),
            saveOverride ?? ((orderId, save, _) =>
            {
                snapshots[orderId] = save.Snapshot;
                return ValueTask.FromResult(StateMachineHttpSaveResult<OrderState>.Saved(save.Snapshot, "v2"));
            }),
            options => { options.EntityIdRouteParameterName = "orderId"; options.DefinitionId = "orders"; });
        await app.StartAsync().ConfigureAwait(false);
        return new AspNetCoreTestHost(app, app.GetTestClient(), snapshots);
    }

    public ValueTask DisposeAsync()
    {
        Client.Dispose();
        return _app.DisposeAsync();
    }

    private static StateMachineDefinition<OrderState, OrderEvent> CreateOrderDefinition()
    {
        return StateMachineDefinition<OrderState, OrderEvent>.Create(builder =>
        {
            builder.State(OrderState.Draft).On(OrderEvent.Submit).GoTo(OrderState.Submitted);
            builder.State(OrderState.Draft).On(OrderEvent.Cancel).GoTo(OrderState.Cancelled);
            builder.State(OrderState.Submitted);
            builder.State(OrderState.Cancelled);
        });
    }
}
