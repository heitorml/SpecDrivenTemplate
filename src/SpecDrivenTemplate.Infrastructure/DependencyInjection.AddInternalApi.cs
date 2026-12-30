using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Infrastructure.InternalApi;

namespace SpecDrivenTemplate.Infrastructure;

public static partial class DependencyInjection
{
    private static IServiceCollection AddInternalApi(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<InternalApiOptions>(configuration.GetSection(InternalApiOptions.Section));
        services.AddSingleton<OAuth2TokenProvider>();
        services.AddTransient<OAuth2ClientCredentialsHandler>();
        services.AddHttpClient("oauth-token")
            .AddStandardResilienceHandler(ConfigureResilience);

        services.AddHttpClient<IInternalCustomerApiClient, InternalCustomerApiClient>((sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptions<InternalApiOptions>>().Value;
                client.BaseAddress = new Uri(opts.BaseUrl);
                client.Timeout = Timeout.InfiniteTimeSpan; // quem manda é a política de timeout
            })
            .AddHttpMessageHandler<OAuth2ClientCredentialsHandler>()
            .AddStandardResilienceHandler(ConfigureResilience);

        return services;
    }
}
