# Projeto — contexto para specs e agentes de IA

## Stack
- .NET 10, Clean Architecture (Domain / Application / Infrastructure / Api)
- PostgreSQL (EF Core + Npgsql), Redis (cache-aside nos repositórios)
- Mensageria atrás de `IMessageBroker`: RabbitMQ, Azure Service Bus, Amazon SQS ou InMemory
  (MassTransit por baixo; provider escolhido em `Messaging:Provider`)
- Auth OAuth2/OIDC (JWT Bearer) com perfis hierárquicos: Admin > Operator > Viewer
- Chamadas a APIs internas com OAuth2 client credentials + retry/circuit breaker/timeout
  (Microsoft.Extensions.Http.Resilience)
- Eventos de domínio -> Outbox (mesma transação) -> broker. Entrega at-least-once:
  consumer idempotente pelo `EventId`.
- Testes: xUnit + Moq + FluentAssertions

## Regras que toda spec deve respeitar
1. Regra de negócio mora no Domain. Handler orquestra; endpoint só traduz HTTP.
2. Nenhum handler referencia SDK de broker, Redis ou EF — só interfaces da Application.
3. Publicação em broker sempre via Outbox. Nunca publicar antes do commit.
4. Contrato de integração é versionado: mudou o formato, crie V2.
5. Endpoint novo declara policy mínima (Viewer/Operator/Admin). Sem policy = não entra.
6. Segredo fora do repositório: user-secrets em dev, variável de ambiente/secret manager fora.
7. Toda spec nova nasce com os testes que a provam (ver rastreabilidade abaixo).
8. Código segue SOLID/Clean Code e segregação (`docs/code-conventions.md`):
   um tipo por arquivo, interface separada da implementação, classe parcial
   por método em services/repositórios/handlers, pastas por responsabilidade.

## Fluxo (resumo — detalhe em docs/spec-driven-workflow.md)
1. `openspec/changes/<nome>/proposal.md` — por quê e o quê (sem código).
2. `openspec/changes/<nome>/specs/<capacidade>/spec.md` — requisitos com cenários Given/When/Then.
3. `openspec/changes/<nome>/design.md` — decisões técnicas e trade-offs.
4. `openspec/changes/<nome>/tasks.md` — tarefas pequenas, cada uma com o teste que a valida.
5. Implementar tarefa a tarefa; teste verde antes da próxima.
6. Ao concluir: fundir o delta em `openspec/specs/<capacidade>/spec.md` (spec viva)
   e arquivar a change.
