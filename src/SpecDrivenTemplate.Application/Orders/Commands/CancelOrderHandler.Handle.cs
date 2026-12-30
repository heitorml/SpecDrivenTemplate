namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class CancelOrderHandler
{
    public async Task<bool> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
            return false;

        order.Cancel(); // regra + evento de domínio dentro do agregado
        _repository.Update(order); // decorator invalida o cache
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
