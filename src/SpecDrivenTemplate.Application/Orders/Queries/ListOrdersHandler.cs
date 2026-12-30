using MediatR;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class ListOrdersHandler(IOrderRepository repository)
    : IRequestHandler<ListOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly IOrderRepository _repository = repository;
}
