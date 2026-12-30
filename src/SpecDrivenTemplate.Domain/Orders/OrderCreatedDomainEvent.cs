using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed record OrderCreatedDomainEvent(Guid OrderId, Guid CustomerId, decimal Total)
    : DomainEventBase;
