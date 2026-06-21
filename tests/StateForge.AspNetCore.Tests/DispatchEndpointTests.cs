using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class DispatchEndpointTests
{
    [Fact]
    public async Task DispatchEndpointAppliesAcceptedEventAndSavesSnapshot()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        var response = await host.Client.PostAsJsonAsync($"/orders/{orderId}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Submit });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<DispatchEventResponse<OrderState, OrderEvent>>();
        Assert.NotNull(body);
        Assert.True(body.Accepted);
        Assert.Equal(OrderEvent.Submit, body.Event);
        Assert.Equal(OrderState.Submitted, body.To!.ActiveState);
        Assert.Equal(OrderState.Submitted, host.Snapshots[orderId].ActiveLeafState);
    }

    [Fact]
    public async Task DispatchEndpointReturnsConflictAndDoesNotSaveForNonPermittedEvent()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Submitted);

        var response = await host.Client.PostAsJsonAsync($"/orders/{orderId}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Cancel });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(OrderState.Submitted, host.Snapshots[orderId].ActiveLeafState);
    }
}
