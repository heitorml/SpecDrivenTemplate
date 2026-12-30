using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Infrastructure.Persistence;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

public sealed partial class OutboxDispatcher
{
    private async Task DispatchBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var broker = scope.ServiceProvider.GetRequiredService<IMessageBroker>();

        var pending = await db.OutboxMessages
            .Where(m => m.ProcessedAt == null && m.Attempts < MaxAttempts)
            .OrderBy(m => m.OccurredAt)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                if (!OutboxEventMapper.KnownTypes.TryGetValue(message.Type, out var type))
                    throw new InvalidOperationException($"Tipo de evento desconhecido na Outbox: {message.Type}");

                var integrationEvent = JsonSerializer.Deserialize(message.Payload, type)
                    ?? throw new InvalidOperationException($"Payload inválido na Outbox: {message.Id}");

                await broker.PublishAsync(integrationEvent, type, cancellationToken);
                message.ProcessedAt = DateTimeOffset.UtcNow;
                message.Error = null;
            }
            catch (Exception ex)
            {
                message.Attempts++;
                message.Error = ex.Message;
                _logger.LogWarning(ex,
                    "Outbox {MessageId}: tentativa {Attempts}/{MaxAttempts} falhou",
                    message.Id, message.Attempts, MaxAttempts);
            }
        }

        if (pending.Count != 0)
            await db.SaveChangesAsync(cancellationToken);
    }
}
