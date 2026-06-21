# ASP.NET Core HTTP Integration

`StateForge.AspNetCore` is an optional integration package for exposing a reusable `StateMachineDefinition<TState, TEvent>` through ASP.NET Core minimal APIs. Core remains free of HTTP and storage dependencies.

## Register services

```csharp
builder.Services.AddStateForgeAspNetCore();
```

## Map one definition for many entities

```csharp
app.MapStateMachine<OrderState, OrderEvent, Guid>(
    "/orders/{orderId:guid}/state",
    OrderStateMachine.Definition,
    loadSnapshotAsync: async (orderId, ct) =>
    {
        var order = await store.FindAsync(orderId, ct);
        return order is null
            ? StateMachineHttpLoadResult<OrderState>.Missing()
            : StateMachineHttpLoadResult<OrderState>.Loaded(order.Snapshot, order.Version);
    },
    saveSnapshotAsync: async (orderId, save, ct) =>
    {
        var saved = await store.TrySaveAsync(orderId, save.Snapshot, save.ExpectedVersion, ct);
        return saved
            ? StateMachineHttpSaveResult<OrderState>.Saved(save.Snapshot)
            : StateMachineHttpSaveResult<OrderState>.ConcurrencyConflict();
    },
    options =>
    {
        options.EntityIdRouteParameterName = "orderId";
        options.DefinitionId = "orders";
    });
```

Mapped endpoints:

- `GET /orders/{orderId}/state`
- `GET /orders/{orderId}/state/permitted-events`
- `POST /orders/{orderId}/state/events`
- `GET /orders/state-machine/definition`
- `GET /orders/state-machine/graph`

Dispatch request bodies include an `event` value serialized by the host JSON configuration. Missing entities return `404`, malformed requests return `400`, non-permitted events and save conflicts return `409`, validation failures return `422`, and runtime/storage failures return sanitized `500` problem details.

Authentication, authorization, tenancy, rate limiting, TLS, and durable storage remain host application responsibilities.
