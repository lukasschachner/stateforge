using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Tests.TestSupport;

namespace StateForge.AspNetCore.Tests;

public sealed class GraphEndpointTests
{
    [Fact]
    public async Task GraphEndpointReturnsRendererNeutralGraph()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();

        var response = await host.Client.GetAsync("/orders/state-machine/graph");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<StateMachineGraphResponse<OrderState, OrderEvent>>();
        Assert.NotNull(body);
        Assert.NotEmpty(body.Nodes);
        Assert.NotEmpty(body.Edges);
    }
}
