using MediatR;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class OrderEndpoints
{
    private static RouteGroupBuilder MapCancelOrder(this RouteGroupBuilder orders)
    {
        orders.MapPost("/{id:guid}/cancel", async (Guid id, IMediator mediator, CancellationToken ct) =>
            {
                var cancelled = await mediator.Send(new CancelOrderCommand(id), ct);
                return cancelled ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization(AuthorizationPolicies.Admin)
            .WithSummary("Cancela pedido (somente Admin)");

        return orders;
    }
}
