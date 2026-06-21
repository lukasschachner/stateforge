using System.Net;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class EndpointMappingTests
{
    [Fact]
    public async Task MapStateMachineMapsEntityAndDiscoveryEndpoints()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync($"/orders/{orderId}/state")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync($"/orders/{orderId}/state/permitted-events")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/orders/state-machine/definition")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/orders/state-machine/graph")).StatusCode);
    }
}
