using MediatR;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record ApplyOrderDiscountCommand(Guid Id, decimal DiscountPercentage) : IRequest<OrderDto?>;

