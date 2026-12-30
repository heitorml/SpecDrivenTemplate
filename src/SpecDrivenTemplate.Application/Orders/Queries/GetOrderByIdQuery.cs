using MediatR;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto?>;
