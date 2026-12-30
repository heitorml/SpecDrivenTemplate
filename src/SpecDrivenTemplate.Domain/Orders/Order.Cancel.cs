using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed partial class Order
{
    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Pedido já cancelado.");

        Status = OrderStatus.Cancelled;
        Raise(new OrderCancelledDomainEvent(Id));
    }
}
