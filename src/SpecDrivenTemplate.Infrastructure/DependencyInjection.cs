using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SpecDrivenTemplate.Infrastructure;

/// <summary>
/// Registro da Infrastructure, segregado por responsabilidade:
/// DependencyInjection.AddPersistence.cs, .AddCaching.cs, .AddMessaging.cs, .AddInternalApi.cs
/// </summary>
public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistence(configuration);
        services.AddCaching(configuration);
        services.AddMessaging(configuration);
        services.AddInternalApi(configuration);
        return services;
    }
}
