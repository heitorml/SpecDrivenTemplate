using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Infrastructure.Caching;
using SpecDrivenTemplate.Infrastructure.Persistence;

namespace SpecDrivenTemplate.Infrastructure;

public static partial class DependencyInjection
{
    private static IServiceCollection AddCaching(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.Section));
        var cacheOptions = configuration.GetSection(CacheOptions.Section).Get<CacheOptions>()
            ?? new CacheOptions();

        if (cacheOptions.Enabled)
        {
            var redis = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException(
                    "ConnectionStrings:Redis não configurada (ou desligue Cache:Enabled).");
            services.AddStackExchangeRedisCache(options => options.Configuration = redis);
            services.AddScoped<ICacheService, RedisCacheService>();
        }
        else
        {
            services.AddScoped<ICacheService, NullCacheService>();
        }

        // Decorator: quem pede IOrderRepository recebe a versão com cache.
        services.AddScoped<IOrderRepository>(sp => new CachedOrderRepository(
            sp.GetRequiredService<OrderRepository>(),
            sp.GetRequiredService<ICacheService>(),
            TimeSpan.FromSeconds(cacheOptions.OrderTtlSeconds)));

        return services;
    }
}
