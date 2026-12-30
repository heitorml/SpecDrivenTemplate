using MediatR;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class OrderEndpoints
{
    private static RouteGroupBuilder MapListOrders(this RouteGroupBuilder orders)
    {
        orders.MapGet("/", async (int? skip, int? take, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new ListOrdersQuery(skip ?? 0, take ?? 50), ct)))
            .RequireAuthorization(AuthorizationPolicies.Viewer)
            .WithSummary("Lista pedidos paginado");

        return orders;
    }
}
