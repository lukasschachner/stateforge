using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class PersistenceCallbackTests
{
    [Fact]
    public async Task OneDefinitionServesMultipleIndependentEntities()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        host.Snapshots[first] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);
        host.Snapshots[second] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        var response = await host.Client.PostAsJsonAsync($"/orders/{first}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Submit });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(OrderState.Submitted, host.Snapshots[first].ActiveLeafState);
        Assert.Equal(OrderState.Draft, host.Snapshots[second].ActiveLeafState);
    }
}
