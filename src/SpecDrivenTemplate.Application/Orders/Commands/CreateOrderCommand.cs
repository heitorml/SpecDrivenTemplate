using MediatR;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<OrderItemDto> Items)
    : IRequest<OrderDto>;
