using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed record OrderItem(string Sku, int Quantity, decimal UnitPrice)
{
    public string Sku { get; init; } = string.IsNullOrWhiteSpace(Sku)
        ? throw new DomainException("Sku é obrigatório.")
        : Sku;

    public int Quantity { get; init; } = Quantity > 0
        ? Quantity
        : throw new DomainException("Quantity deve ser maior que zero.");

    public decimal UnitPrice { get; init; } = UnitPrice >= 0
        ? UnitPrice
        : throw new DomainException("UnitPrice não pode ser negativo.");
}
