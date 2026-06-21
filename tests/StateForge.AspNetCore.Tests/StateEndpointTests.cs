using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class StateEndpointTests
{
    [Fact]
    public async Task StateEndpointReturnsCurrentSnapshotForEntity()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft, sequence: 7);

        var response = await host.Client.GetAsync($"/orders/{orderId}/state");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<StateMachineStateResponse<OrderState>>();
        Assert.NotNull(body);
        Assert.Equal(orderId.ToString(), body.EntityId);
        Assert.Equal("SingleLeaf", body.Snapshot.Kind);
        Assert.Equal(OrderState.Draft, body.Snapshot.ActiveState);
        Assert.Equal(7, body.Snapshot.Sequence);
    }

    [Fact]
    public async Task StateEndpointReturnsNotFoundForMissingEntity()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();

        var response = await host.Client.GetAsync($"/orders/{Guid.NewGuid()}/state");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
