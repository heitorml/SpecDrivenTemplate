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
}
