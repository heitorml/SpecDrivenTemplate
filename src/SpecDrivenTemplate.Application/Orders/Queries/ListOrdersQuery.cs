using MediatR;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record ListOrdersQuery(int Skip = 0, int Take = 50) : IRequest<IReadOnlyList<OrderDto>>;
