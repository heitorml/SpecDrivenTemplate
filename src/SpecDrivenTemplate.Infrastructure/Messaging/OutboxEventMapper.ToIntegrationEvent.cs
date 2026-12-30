using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Application.Orders;
using SpecDrivenTemplate.Domain.Common;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

public static partial class OutboxEventMapper
{
    public static IIntegrationEvent? ToIntegrationEvent(IDomainEvent domainEvent) => domainEvent switch
    {
        OrderCreatedDomainEvent e => new OrderCreatedIntegrationEvent(e.OrderId, e.CustomerId, e.Total)
            { EventId = e.EventId, OccurredAt = e.OccurredAt },
        OrderCancelledDomainEvent e => new OrderCancelledIntegrationEvent(e.OrderId)
            { EventId = e.EventId, OccurredAt = e.OccurredAt },
        OrderDiscountAppliedDomainEvent e => new OrderDiscountAppliedIntegrationEvent(
                e.OrderId, e.DiscountPercentage, e.Total)
            { EventId = e.EventId, OccurredAt = e.OccurredAt },
        _ => null
    };
}
