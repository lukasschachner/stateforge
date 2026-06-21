using System.Net.Http.Json;
using StateForge.AspNetCore.Dtos;
using StateForge.AspNetCore.Execution;
using StateForge.AspNetCore.Tests.TestSupport;
using StateForge.Core.Execution;

namespace StateForge.AspNetCore.Tests;

public sealed class CancellationTests
{
    [Fact]
    public async Task DispatchPassesCancellationTokenToSaveCallback()
    {
        var observedCancelableToken = false;
        await using var host = await AspNetCoreTestHost.StartAsync((_, save, ct) =>
        {
            observedCancelableToken = ct.CanBeCanceled;
            return ValueTask.FromResult(StateMachineHttpSaveResult<OrderState>.Saved(save.Snapshot));
        });
        var orderId = Guid.NewGuid();
        host.Snapshots[orderId] = ActiveStateSnapshot<OrderState>.SingleLeaf(OrderState.Draft);

        await host.Client.PostAsJsonAsync($"/orders/{orderId}/state/events", new DispatchEventRequest<OrderEvent> { Event = OrderEvent.Submit });

        Assert.True(observedCancelableToken);
    }
}
