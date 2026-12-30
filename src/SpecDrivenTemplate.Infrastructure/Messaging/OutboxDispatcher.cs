using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

/// <summary>
/// Publica as linhas pendentes da Outbox no broker, com retry e teto de tentativas.
/// Entrega é at-least-once: consumer precisa ser idempotente (use o EventId).
/// </summary>
public sealed partial class OutboxDispatcher(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxDispatcher> logger) : BackgroundService
{
    private const int MaxAttempts = 10;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<OutboxDispatcher> _logger = logger;
}
