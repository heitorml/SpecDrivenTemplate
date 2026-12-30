using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

/// <summary>
/// Agregado de exemplo do template. Regras aqui dentro, nunca no handler:
/// o handler orquestra (busca, chama, salva); quem decide o que é válido é o domínio.
/// Spec correspondente: openspec/specs/orders/spec.md
/// Cada método mora no seu arquivo parcial: Order.Create.cs, Order.Cancel.cs...
/// </summary>
public sealed partial class Order : AggregateRoot
{
    public const decimal MinDiscountPercentage = 0m;
    public const decimal MaxDiscountPercentage = 30m;

    // Construtor para o EF Core.
    private Order()
    {
    }

    private Order(Guid customerId, IReadOnlyCollection<OrderItem> items)
    {
        CustomerId = customerId;
        Items.AddRange(items);
        Status = OrderStatus.Created;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];
    public decimal Subtotal => Items.Sum(i => i.Quantity * i.UnitPrice);
    public decimal Total => Math.Round(
        Subtotal * (1m - DiscountPercentage / 100m),
        2,
        MidpointRounding.AwayFromZero);
}
