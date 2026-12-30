using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class CreateOrderHandler
{
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var items = request.Items
            .Select(i => new OrderItem(i.Sku, i.Quantity, i.UnitPrice))
            .ToList();

        var order = Order.Create(request.CustomerId, items); // levanta OrderCreatedDomainEvent

        await _repository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken); // agregado + Outbox, mesma transação

        return OrderDto.From(order);
    }
}
