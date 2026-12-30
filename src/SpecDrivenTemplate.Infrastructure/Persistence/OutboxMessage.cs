namespace SpecDrivenTemplate.Infrastructure.Persistence;

/// <summary>
/// Linha da Outbox: evento gravado na mesma transação do agregado e
/// publicado depois pelo OutboxDispatcher. Sem isso, "salvou mas não publicou"
/// (ou o contrário) vira inconsistência silenciosa entre serviços.
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = "";
    public string Payload { get; set; } = "";
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAt { get; set; }
    public int Attempts { get; set; }
    public string? Error { get; set; }
}
