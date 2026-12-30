using MediatR;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Application.Orders;

/// <summary>Um método por arquivo parcial: CreateOrderHandler.Handle.cs</summary>
public sealed partial class CreateOrderHandler(
    IOrderRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _repository = repository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
}
