namespace SpecDrivenTemplate.Application.Abstractions;

/// <summary>
/// Interface genérica de mensageria. A implementação (RabbitMQ, Azure Service Bus,
/// Amazon SQS ou InMemory) é escolhida por configuração: Messaging:Provider.
/// Nenhum handler referencia SDK de broker — só esta interface.
/// </summary>
public interface IMessageBroker
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class, IIntegrationEvent;

    /// <summary>Publicação por tipo em runtime — usada pelo dispatcher da Outbox.</summary>
    Task PublishAsync(object integrationEvent, Type eventType, CancellationToken cancellationToken = default);
}
