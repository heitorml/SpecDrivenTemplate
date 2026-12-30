using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Domain.Orders;

public sealed record OrderDiscountAppliedDomainEvent(
    Guid OrderId,
    decimal DiscountPercentage,
    decimal Total) : DomainEventBase;

