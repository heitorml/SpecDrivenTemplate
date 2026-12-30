using FluentAssertions;
using SpecDrivenTemplate.Application.Orders;
using SpecDrivenTemplate.Domain.Orders;
using SpecDrivenTemplate.Infrastructure.Messaging;

namespace SpecDrivenTemplate.UnitTests.Infrastructure;

// REQ-EVT-001: evento de domínio vira contrato de integração conhecido pelo dispatcher.
public sealed class OutboxEventMapperTests
{
    [Fact]
    public void OrderCreated_MapsToIntegrationEvent_PreservingEventId()
    {
        var domainEvent = new OrderCreatedDomainEvent(Guid.NewGuid(), Guid.NewGuid(), 99m);

        var integration = OutboxEventMapper.ToIntegrationEvent(domainEvent);

        integration.Should().BeOfType<OrderCreatedIntegrationEvent>();
        integration!.EventId.Should().Be(domainEvent.EventId);
        OutboxEventMapper.KnownTypes.Should().ContainKey(integration.GetType().FullName!);
    }

    [Fact] // REQ-ORD-008, REQ-EVT-001: OrderDiscountApplied vira contrato de integração preservando EventId e OccurredAt
    public void OrderDiscountApplied_MapsToIntegrationEvent_PreservingEventId()
    {
        var orderId = Guid.NewGuid();
        var domainEvent = new OrderDiscountAppliedDomainEvent(orderId, 15m, 85m);

        var integration = OutboxEventMapper.ToIntegrationEvent(domainEvent);

        var discountEvent = integration.Should().BeOfType<OrderDiscountAppliedIntegrationEvent>().Subject;
        discountEvent.OrderId.Should().Be(orderId);
        discountEvent.DiscountPercentage.Should().Be(15m);
        discountEvent.Total.Should().Be(85m);
        discountEvent.EventId.Should().Be(domainEvent.EventId);
        discountEvent.OccurredAt.Should().Be(domainEvent.OccurredAt);
        OutboxEventMapper.KnownTypes.Should().ContainKey(discountEvent.GetType().FullName!);
    }
}
