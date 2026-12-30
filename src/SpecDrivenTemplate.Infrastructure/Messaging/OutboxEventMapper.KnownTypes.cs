using SpecDrivenTemplate.Application.Orders;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

public static partial class OutboxEventMapper
{
    /// <summary>Tipos que o dispatcher sabe desserializar a partir da Outbox.</summary>
    public static readonly IReadOnlyDictionary<string, Type> KnownTypes =
        new Dictionary<string, Type>
        {
            [typeof(OrderCreatedIntegrationEvent).FullName!] = typeof(OrderCreatedIntegrationEvent),
            [typeof(OrderCancelledIntegrationEvent).FullName!] = typeof(OrderCancelledIntegrationEvent),
            [typeof(OrderDiscountAppliedIntegrationEvent).FullName!] = typeof(OrderDiscountAppliedIntegrationEvent)
        };
}
