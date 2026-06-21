namespace StateForge.AspNetCore;

/// <summary>Options shared by StateForge ASP.NET Core endpoint mappings.</summary>
public sealed class StateForgeAspNetCoreOptions
{
    /// <summary>Default OpenAPI tag applied to mapped state machine endpoints.</summary>
    public string DefaultEndpointTag { get; set; } = "StateForge";

    /// <summary>Whether sanitized diagnostics may be included in problem detail extensions.</summary>
    public bool IncludeDiagnosticsInProblemDetails { get; set; } = true;
}
