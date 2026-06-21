using System.Text.Json;

namespace StateForge.AspNetCore.Dtos;

/// <summary>Request body used to dispatch an event to an entity state machine.</summary>
public sealed class DispatchEventRequest<TEvent>
{
    /// <summary>Event value to dispatch. It is deserialized by the host JSON configuration.</summary>
    public TEvent? Event { get; init; }
    /// <summary>Optional untrusted metadata supplied by the client.</summary>
    public IDictionary<string, JsonElement>? Metadata { get; init; }
    /// <summary>Optional client correlation identifier.</summary>
    public string? CorrelationId { get; init; }
}
