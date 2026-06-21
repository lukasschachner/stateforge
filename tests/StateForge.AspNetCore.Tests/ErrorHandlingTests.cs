using System.Net;
using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Execution;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class ErrorHandlingTests
{
    [Fact]
    public async Task DispatchReturnsBadRequestForMalformedBody()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        var response = await host.Client.PostAsync($"/orders/{orderId}/state/events", new StringContent("{", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DispatchReturnsNotFoundForMissingEntity()
    {
        await using var host = await AspNetCoreTestHost.StartAsync();

        var response = await host.Client.PostAsJsonAsync($"/orders/{Guid.NewGuid()}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Submit });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DispatchReturnsConflictWhenSaveReportsConcurrencyConflict()
    {
        await using var host = await AspNetCoreTestHost.StartAsync((_, _, _) => ValueTask.FromResult(StateMachineHttpSaveResult<OrderState>.ConcurrencyConflict()));
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        var response = await host.Client.PostAsJsonAsync($"/orders/{orderId}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Submit });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(OrderState.Draft, host.Snapshots[orderId].ActiveLeafState);
    }

    [Fact]
    public async Task DispatchReturnsUnprocessableEntityWhenSaveReportsValidationFailure()
    {
        await using var host = await AspNetCoreTestHost.StartAsync((_, _, _) => ValueTask.FromResult(StateMachineHttpSaveResult<OrderState>.ValidationFailure()));
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        var response = await host.Client.PostAsJsonAsync($"/orders/{orderId}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Submit });

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
    }
}
