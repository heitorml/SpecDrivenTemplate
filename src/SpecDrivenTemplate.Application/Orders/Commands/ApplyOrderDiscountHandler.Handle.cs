namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class ApplyOrderDiscountHandler
{
    public async Task<OrderDto?> Handle(ApplyOrderDiscountCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
            return null;

        order.ApplyDiscount(request.DiscountPercentage); // regra + evento de domínio dentro do agregado
        _repository.Update(order); // decorator invalida o cache
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OrderDto.From(order);
    }
}

