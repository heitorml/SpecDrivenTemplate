namespace SpecDrivenTemplate.Domain.Common;

/// <summary>
/// Evento de domínio: fato que já aconteceu dentro do agregado.
/// Não conhece broker, HTTP nem banco — quem traduz para integração é a Infrastructure (Outbox).
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredAt { get; }
}
