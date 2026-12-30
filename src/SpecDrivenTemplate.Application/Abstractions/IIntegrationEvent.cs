namespace SpecDrivenTemplate.Application.Abstractions;

/// <summary>
/// Contrato de integração publicado no broker. Diferente do evento de domínio:
/// é versionado, serializável e pensado para quem consome fora deste serviço.
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredAt { get; }
}
