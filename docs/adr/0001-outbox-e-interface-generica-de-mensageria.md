# ADR 0001 — Outbox + interface genérica de mensageria

## Contexto
Serviços precisam publicar eventos sem acoplar handler a SDK de broker e
sem o risco de salvar no banco e falhar ao publicar (ou o contrário).

## Decisão
- Handler só conhece `IMessageBroker` e eventos de integração versionados.
- Eventos de domínio são convertidos e gravados na tabela `outbox_messages`
  na mesma transação do agregado (`UnitOfWork`).
- `OutboxDispatcher` publica com retry e teto de tentativas.
- Transporte (RabbitMQ / Azure Service Bus / Amazon SQS / InMemory) é
  configuração, via MassTransit atrás da interface.

## Consequências
- Entrega at-least-once: consumer idempotente pelo `EventId`.
- Latência de publicação = intervalo de polling (5s). Se precisar de menos,
  reduza o polling ou use notificação (LISTEN/NOTIFY) — meça antes.
- Trocar de broker não toca em handler nenhum; trocar o MassTransit por SDK
  puro também não, desde que a interface seja mantida.
