namespace StateForge.AspNetCore.Execution;

/// <summary>Safe diagnostic information returned by host callbacks or adapter validation.</summary>
public sealed record StateMachineHttpDiagnostic(string Code, string Message, bool SafeToExpose = true);
