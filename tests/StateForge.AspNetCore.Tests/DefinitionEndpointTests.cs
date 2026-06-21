using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Tests.TestSupport;

namespace StateForge.AspNetCore.Tests;

public sealed class DefinitionEndpointTests
{
    [Fact]
    public async Task DefinitionEndpointReturnsDefinitionMetadata()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();

        var response = await host.Client.GetAsync("/orders/state-machine/definition");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<StateMachineDefinitionResponse<OrderState>>();
        Assert.NotNull(body);
        Assert.Equal("orders", body.DefinitionId);
        Assert.Contains(OrderState.Draft, body.States);
        Assert.Contains("Submit", body.Events);
    }
}
