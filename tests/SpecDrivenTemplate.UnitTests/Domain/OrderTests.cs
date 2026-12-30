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
}
