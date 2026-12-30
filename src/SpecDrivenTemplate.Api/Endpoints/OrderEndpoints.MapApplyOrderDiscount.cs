using MediatR;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class OrderEndpoints
{
    private static RouteGroupBuilder MapApplyOrderDiscount(this RouteGroupBuilder orders)
    {
        orders.MapPost("/{id:guid}/discount", async (
                Guid id,
                ApplyOrderDiscountRequest request,
                IMediator mediator,
                CancellationToken ct) =>
            {
                var updated = await mediator.Send(
                    new ApplyOrderDiscountCommand(id, request.DiscountPercentage), ct);
                return updated is null ? Results.NotFound() : Results.Ok(updated);
            })
            .RequireAuthorization(AuthorizationPolicies.Operator)
            .WithSummary("Aplica desconto percentual ao pedido (Operator ou Admin)");

        return orders;
    }
}

