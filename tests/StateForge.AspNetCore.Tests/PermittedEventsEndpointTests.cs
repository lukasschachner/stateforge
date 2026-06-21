using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class PermittedEventsEndpointTests
{
    [Fact]
    public async Task PermittedEventsEndpointReturnsDeterministicEventsForCurrentState()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        var response = await host.Client.GetAsync($"/orders/{orderId}/state/permitted-events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<StateMachinePermittedEventsResponse<OrderState>>();
        Assert.NotNull(body);
        Assert.Equal(["Cancel", "Submit"], body.Events.Select(e => e.Event).ToArray());
    }
}
