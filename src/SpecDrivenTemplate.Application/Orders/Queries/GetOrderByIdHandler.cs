using MediatR;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class GetOrderByIdHandler(IOrderRepository repository)
    : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IOrderRepository _repository = repository;
}
