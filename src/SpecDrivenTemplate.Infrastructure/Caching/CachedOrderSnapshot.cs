using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Caching;

/// <summary>
/// Snapshot serializável do pedido para o Redis — nunca serialize o agregado
/// direto (eventos de domínio, setters privados).
/// </summary>
public sealed record CachedOrderSnapshot(
    Guid Id,
    Guid CustomerId,
    string Status,
    DateTimeOffset CreatedAt,
    List<CachedOrderItemSnapshot> Items)
{
    public static CachedOrderSnapshot From(Order order) => new(
        order.Id, order.CustomerId, order.Status.ToString(), order.CreatedAt,
        order.Items.Select(i => new CachedOrderItemSnapshot(i.Sku, i.Quantity, i.UnitPrice)).ToList());

    public Order ToOrder() => Order.Restore(
        Id, CustomerId, Enum.Parse<OrderStatus>(Status), CreatedAt,
        Items.Select(i => new OrderItem(i.Sku, i.Quantity, i.UnitPrice)).ToList());
}
