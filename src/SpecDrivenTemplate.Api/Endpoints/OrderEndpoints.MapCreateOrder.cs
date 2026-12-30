using MediatR;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class OrderEndpoints
{
    private static RouteGroupBuilder MapCreateOrder(this RouteGroupBuilder orders)
    {
        orders.MapPost("/", async (CreateOrderCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var created = await mediator.Send(command, ct);
                return Results.Created($"/orders/{created.Id}", created);
            })
            .RequireAuthorization(AuthorizationPolicies.Operator)
            .WithSummary("Cria pedido (Operator ou Admin)");

        return orders;
    }
}
