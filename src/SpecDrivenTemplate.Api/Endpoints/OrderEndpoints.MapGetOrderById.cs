using MediatR;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class OrderEndpoints
{
    private static RouteGroupBuilder MapGetOrderById(this RouteGroupBuilder orders)
    {
        orders.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
            {
                var order = await mediator.Send(new GetOrderByIdQuery(id), ct);
                return order is null ? Results.NotFound() : Results.Ok(order);
            })
            .RequireAuthorization(AuthorizationPolicies.Viewer)
            .WithSummary("Busca pedido por Id (cache Redis no repositório)");

        return orders;
    }
}
