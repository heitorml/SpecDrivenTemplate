using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal DiscountPercentage,
    decimal Total,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemDto> Items)
{
    public static OrderDto From(Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.DiscountPercentage,
        order.Total,
        order.CreatedAt,
        order.Items.Select(i => new OrderItemDto(i.Sku, i.Quantity, i.UnitPrice)).ToList());
}
