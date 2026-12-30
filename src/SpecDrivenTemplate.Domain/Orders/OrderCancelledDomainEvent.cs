using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed record OrderCancelledDomainEvent(Guid OrderId) : DomainEventBase;
