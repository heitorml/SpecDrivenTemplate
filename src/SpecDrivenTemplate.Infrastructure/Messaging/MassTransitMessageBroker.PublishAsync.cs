using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

public sealed partial class MassTransitMessageBroker
{
    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class, IIntegrationEvent =>
        _publishEndpoint.Publish(integrationEvent, cancellationToken);
}
