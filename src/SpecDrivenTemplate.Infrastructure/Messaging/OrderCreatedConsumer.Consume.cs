using MassTransit;
using Microsoft.Extensions.Logging;
using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

public sealed partial class OrderCreatedConsumer
{
    public Task Consume(ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        _logger.LogInformation(
            "OrderCreated recebido: pedido {OrderId}, cliente {CustomerId}, total {Total}",
            context.Message.OrderId, context.Message.CustomerId, context.Message.Total);
        return Task.CompletedTask;
    }
}
