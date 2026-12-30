using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed partial class Order
{
    public void ApplyDiscount(decimal discountPercentage)
    {
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Não é possível aplicar desconto em pedido cancelado.");

        if (discountPercentage < MinDiscountPercentage || discountPercentage > MaxDiscountPercentage)
            throw new DomainException(
                $"O desconto deve estar entre {MinDiscountPercentage}% e {MaxDiscountPercentage}%.");

        if (Math.Round(discountPercentage, 2) != discountPercentage)
            throw new DomainException("O desconto deve ter no máximo 2 casas decimais.");

        DiscountPercentage = discountPercentage;
        Raise(new OrderDiscountAppliedDomainEvent(Id, DiscountPercentage, Total));
    }
}

