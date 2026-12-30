using MassTransit;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

/// <summary>
/// Implementação da interface genérica sobre o MassTransit.
/// Trocar RabbitMQ por Service Bus ou SQS é configuração (Messaging:Provider),
/// não mudança de código em handler nenhum. Um arquivo parcial por método.
/// </summary>
public sealed partial class MassTransitMessageBroker(IPublishEndpoint publishEndpoint) : IMessageBroker
{
    private readonly IPublishEndpoint _publishEndpoint = publishEndpoint;
}
