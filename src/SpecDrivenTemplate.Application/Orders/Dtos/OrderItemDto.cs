namespace SpecDrivenTemplate.Application.Orders;

public sealed record OrderItemDto(string Sku, int Quantity, decimal UnitPrice);
