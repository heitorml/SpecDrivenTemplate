namespace SpecDrivenTemplate.Infrastructure.Messaging;

public sealed partial class MassTransitMessageBroker
{
    public Task PublishAsync(object integrationEvent, Type eventType, CancellationToken cancellationToken = default) =>
        _publishEndpoint.Publish(integrationEvent, eventType, cancellationToken);
}
