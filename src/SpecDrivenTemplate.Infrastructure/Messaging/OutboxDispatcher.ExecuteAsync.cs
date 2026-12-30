using Microsoft.Extensions.Logging;

namespace SpecDrivenTemplate.Infrastructure.Messaging;

public sealed partial class OutboxDispatcher
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchBatchAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Falha no ciclo do OutboxDispatcher");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }
}
