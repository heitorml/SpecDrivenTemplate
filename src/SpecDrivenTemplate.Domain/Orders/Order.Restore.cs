namespace SpecDrivenTemplate.Domain.Orders;

public sealed partial class Order
{
    /// <summary>Reidrata um pedido vindo do cache/banco sem disparar eventos.</summary>
    public static Order Restore(Guid id, Guid customerId, OrderStatus status,
        DateTimeOffset createdAt, IReadOnlyCollection<OrderItem> items,
        decimal discountPercentage = 0m) =>
        new(customerId, items)
        {
            Id = id,
            Status = status,
            CreatedAt = createdAt,
            DiscountPercentage = discountPercentage
        };
}
