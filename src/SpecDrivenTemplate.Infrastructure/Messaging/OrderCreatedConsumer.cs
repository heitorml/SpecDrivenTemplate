using MassTransit;
using Microsoft.Extensions.Logging;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

/// <summary>Consumer de exemplo: prova o caminho Outbox -> broker -> consumer.</summary>
public sealed partial class OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
    : IConsumer<OrderCreatedIntegrationEvent>
{
    private readonly ILogger<OrderCreatedConsumer> _logger = logger;
}
