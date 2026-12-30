using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class CustomerEndpoints
{
    private static IEndpointRouteBuilder MapInternalCustomer(this IEndpointRouteBuilder app)
    {
        // Exemplo de chamada a API interna com OAuth2 client credentials + resiliência.
        app.MapGet("/customers/{id:guid}/internal",
                async (Guid id, IInternalCustomerApiClient client, CancellationToken ct) =>
                {
                    var customer = await client.GetCustomerAsync(id, ct);
                    return customer is null ? Results.NotFound() : Results.Ok(customer);
                })
            .RequireAuthorization(AuthorizationPolicies.Viewer)
            .WithTags("Internal")
            .WithSummary("Busca cliente na API interna (OAuth2 + retry + circuit breaker)");

        return app;
    }
}
