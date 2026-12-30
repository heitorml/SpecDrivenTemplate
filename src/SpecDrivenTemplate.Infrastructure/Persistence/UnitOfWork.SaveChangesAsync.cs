using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SpecDrivenTemplate.Domain.Common;
using SpecDrivenTemplate.Infrastructure.Messaging;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class UnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Eventos de domínio -> Outbox, na mesma transação do agregado.
        var aggregates = _db.ChangeTracker.Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count != 0)
            .Select(e => e.Entity)
            .ToList();

        foreach (var aggregate in aggregates)
        {
            foreach (var domainEvent in aggregate.DomainEvents)
            {
                var integrationEvent = OutboxEventMapper.ToIntegrationEvent(domainEvent);
                if (integrationEvent is null)
                    continue; // evento só interno ao domínio: não publica

                _db.OutboxMessages.Add(new OutboxMessage
                {
                    Id = integrationEvent.EventId,
                    Type = integrationEvent.GetType().FullName!,
                    Payload = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType()),
                    OccurredAt = integrationEvent.OccurredAt
                });
            }

            aggregate.ClearDomainEvents();
        }

        return await _db.SaveChangesAsync(cancellationToken);
    }
}
