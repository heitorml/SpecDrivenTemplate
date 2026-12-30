namespace SpecDrivenTemplate.Infrastructure.Messaging;

/// <summary>
/// Traduz evento de domínio (interno) para evento de integração (contrato público).
/// Novo evento? Adicione o case em OutboxEventMapper.ToIntegrationEvent.cs
/// e o tipo em OutboxEventMapper.KnownTypes.cs.
/// </summary>
public static partial class OutboxEventMapper;
