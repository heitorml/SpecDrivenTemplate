using MediatR;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class ApplyOrderDiscountHandler(
    IOrderRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApplyOrderDiscountCommand, OrderDto?>
{
    private readonly IOrderRepository _repository = repository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
}

