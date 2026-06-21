using StateForge.Core.Definitions;

namespace StateForge.Core.Execution;

/// <summary>Wraps a lifecycle action failure with non-executable summary context.</summary>
public sealed class ActionExecutionException : Exception
{
    public ActionExecutionException()
        : base("Action execution failed.") { }

    public ActionExecutionException(string message)
        : base(message) { }

    public ActionExecutionException(string message, Exception innerException)
        : base(message, innerException) { }

    public ActionExecutionException(ActionSummary action, object? owner, Exception innerException)
        : base($"{action.DisplayName} failed during {action.Phase} action execution: {innerException.Message}",
            innerException)
    {
        Action = action ?? throw new ArgumentNullException(nameof(action));
        Owner = owner;
    }

    public ActionSummary Action { get; } = default!;
    public object? Owner { get; }
    public TransitionLifecyclePhase Phase => Action.Phase;
}