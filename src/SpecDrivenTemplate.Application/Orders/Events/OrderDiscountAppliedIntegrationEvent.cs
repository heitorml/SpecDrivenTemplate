using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Application.Orders;

// Contrato publicado (V1). Mudou o formato? Crie V2, não quebre quem já consome a V1.
public sealed record OrderDiscountAppliedIntegrationEvent(
    Guid OrderId,
    decimal DiscountPercentage,
    decimal Total) : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}

