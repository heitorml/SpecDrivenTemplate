namespace SpecDrivenTemplate.Api.Endpoints;

/// <summary>Endpoints de Customers (exemplo de integração com API interna).</summary>
public static partial class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapInternalCustomer();
        return app;
    }
}
