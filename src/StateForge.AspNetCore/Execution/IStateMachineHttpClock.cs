namespace StateForge.AspNetCore.Execution;

/// <summary>Provides deterministic timestamps for HTTP responses.</summary>
public interface IStateMachineHttpClock
{
    /// <summary>Gets the current UTC timestamp.</summary>
    DateTimeOffset UtcNow { get; }
}

internal sealed class SystemStateMachineHttpClock : IStateMachineHttpClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
