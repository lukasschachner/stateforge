using Microsoft.Extensions.DependencyInjection;
using StateForge.AspNetCore.Execution;

namespace StateForge.AspNetCore.DependencyInjection;

/// <summary>Service registration helpers for the optional StateForge ASP.NET Core integration.</summary>
public static class StateForgeAspNetCoreServiceCollectionExtensions
{
    /// <summary>Registers adapter services. Storage providers, authentication, and authorization remain host responsibilities.</summary>
    public static IServiceCollection AddStateForgeAspNetCore(this IServiceCollection services, Action<StateForgeAspNetCoreOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new StateForgeAspNetCoreOptions();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.AddSingleton<IStateMachineHttpClock, SystemStateMachineHttpClock>();
        return services;
    }
}
