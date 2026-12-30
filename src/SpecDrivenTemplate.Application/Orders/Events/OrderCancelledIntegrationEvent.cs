using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record OrderCancelledIntegrationEvent(Guid OrderId) : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}
