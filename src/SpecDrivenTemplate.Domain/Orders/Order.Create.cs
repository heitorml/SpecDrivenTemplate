using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed partial class Order
{
    public static Order Create(Guid customerId, IReadOnlyCollection<OrderItem> items)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("CustomerId é obrigatório.");
        if (items.Count == 0)
            throw new DomainException("Um pedido precisa de pelo menos um item.");

        var order = new Order(customerId, items);
        order.Raise(new OrderCreatedDomainEvent(order.Id, order.CustomerId, order.Total));
        return order;
    }
}
