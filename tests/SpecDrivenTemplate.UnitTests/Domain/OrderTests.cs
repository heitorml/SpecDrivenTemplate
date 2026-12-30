using FluentAssertions;
using SpecDrivenTemplate.Domain.Common;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.UnitTests.Domain;

// Spec: openspec/specs/orders/spec.md — cada teste cita o requisito que cobre.
public sealed class OrderTests
{
    [Fact] // REQ-ORD-001: criar pedido válido levanta OrderCreated
    public void Create_WithValidItems_RaisesOrderCreatedAndTotals()
    {
        var order = Order.Create(Guid.NewGuid(),
            [new OrderItem("SKU-1", 2, 10m), new OrderItem("SKU-2", 1, 5m)]);

        order.Total.Should().Be(25m);
        order.Status.Should().Be(OrderStatus.Created);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCreatedDomainEvent>();
    }

    [Fact] // REQ-ORD-005: pedido recém-criado sem desconto nasce com DiscountPercentage = 0 e Total = Subtotal
    public void Create_WithoutDiscount_StartsWithZeroDiscountAndTotalEqualsSubtotal()
    {
        var order = Order.Create(Guid.NewGuid(),
            [new OrderItem("SKU-1", 2, 10.50m), new OrderItem("SKU-2", 1, 4.25m)]);

        order.DiscountPercentage.Should().Be(0m);
        order.Subtotal.Should().Be(25.25m);
        order.Total.Should().Be(order.Subtotal);
    }

    [Fact] // REQ-ORD-002: pedido sem itens é rejeitado
    public void Create_WithoutItems_Throws()
    {
        var act = () => Order.Create(Guid.NewGuid(), []);
        act.Should().Throw<DomainException>();
    }

    [Fact] // REQ-ORD-003: item com quantidade inválida é rejeitado
    public void Item_WithZeroQuantity_Throws()
    {
        var act = () => new OrderItem("SKU-1", 0, 10m);
        act.Should().Throw<DomainException>();
    }

    [Fact] // REQ-ORD-004: cancelar levanta OrderCancelled; cancelar de novo falha
    public void Cancel_RaisesEvent_AndSecondCancelThrows()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 10m)]);
        order.ClearDomainEvents();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCancelledDomainEvent>();
        order.Invoking(o => o.Cancel()).Should().Throw<DomainException>();
    }

    [Fact] // REQ-ORD-005, REQ-ORD-008: desconto válido recalcula total e levanta OrderDiscountApplied
    public void ApplyDiscount_ValidPercentage_RecalculatesTotalAndRaisesEvent()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 2, 50m)]);
        order.ClearDomainEvents();

        order.ApplyDiscount(15m);

        order.Subtotal.Should().Be(100m);
        order.DiscountPercentage.Should().Be(15m);
        order.Total.Should().Be(85m);
        var evt = order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderDiscountAppliedDomainEvent>().Subject;
        evt.OrderId.Should().Be(order.Id);
        evt.DiscountPercentage.Should().Be(15m);
        evt.Total.Should().Be(85m);
    }

    [Fact] // REQ-ORD-005, REQ-ORD-008: limite máximo de 30% é aceito
    public void ApplyDiscount_MaximumBoundary_Succeeds()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 2, 100m)]);
        order.ClearDomainEvents();

        order.ApplyDiscount(30m);

        order.DiscountPercentage.Should().Be(30m);
        order.Total.Should().Be(140m);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderDiscountAppliedDomainEvent>();
    }

    [Fact] // REQ-ORD-005, REQ-ORD-008: reaplicação substitui percentual anterior e 0% remove desconto emitindo evento
    public void ApplyDiscount_ReapplyAndZeroPercent_ReplacesPreviousAndRaisesEvent()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 2, 100m)]);
        order.ApplyDiscount(10m);
        order.ClearDomainEvents();

        order.ApplyDiscount(25m);

        order.DiscountPercentage.Should().Be(25m);
        order.Total.Should().Be(150m);
        order.DomainEvents.Should().ContainSingle();

        order.ClearDomainEvents();
        order.ApplyDiscount(0m);

        order.DiscountPercentage.Should().Be(0m);
        order.Total.Should().Be(200m);
        var evt = order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderDiscountAppliedDomainEvent>().Subject;
        evt.DiscountPercentage.Should().Be(0m);
        evt.Total.Should().Be(200m);
    }

    [Fact] // REQ-ORD-005: arredondamento de meio centavo usa MidpointRounding.AwayFromZero
    public void ApplyDiscount_HalfCentTotal_RoundsAwayFromZero()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 10.05m)]);

        order.ApplyDiscount(10m);

        order.Subtotal.Should().Be(10.05m);
        order.Total.Should().Be(9.05m);
    }

    [Theory] // REQ-ORD-006: faixa fora de [0, 30] é rejeitada pelo domínio sem alterar estado
    [InlineData(-0.01)]
    [InlineData(-1)]
    [InlineData(30.01)]
    [InlineData(50)]
    public void ApplyDiscount_OutOfRange_ThrowsAndDoesNotMutateOrRaiseEvent(decimal percentage)
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 100m)]);
        order.ClearDomainEvents();

        order.Invoking(o => o.ApplyDiscount(percentage)).Should().Throw<DomainException>();

        order.DiscountPercentage.Should().Be(0m);
        order.Total.Should().Be(100m);
        order.DomainEvents.Should().BeEmpty();
    }

    [Fact] // REQ-ORD-006: percentual com mais de 2 casas decimais é rejeitado
    public void ApplyDiscount_MoreThanTwoDecimalPlaces_Throws()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 100m)]);
        order.ClearDomainEvents();

        order.Invoking(o => o.ApplyDiscount(10.123m)).Should().Throw<DomainException>();

        order.DiscountPercentage.Should().Be(0m);
        order.DomainEvents.Should().BeEmpty();
    }

    [Fact] // REQ-ORD-006: pedido cancelado não aceita desconto
    public void ApplyDiscount_CancelledOrder_ThrowsAndRaisesNoEvent()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 100m)]);
        order.Cancel();
        order.ClearDomainEvents();

        order.Invoking(o => o.ApplyDiscount(10m)).Should().Throw<DomainException>();

        order.DiscountPercentage.Should().Be(0m);
        order.DomainEvents.Should().BeEmpty();
    }
}
