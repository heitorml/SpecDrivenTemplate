# SpecDrivenTemplate

Template de API em **Clean Architecture (.NET 10)** pensado para
**Spec-Driven Development**: a spec vem antes do código, cada requisito tem
ID e o teste que o prova, e um agente de IA consegue trabalhar no repo
seguindo `AGENTS.md` + `openspec/`.

## O que já vem pronto

| Peça | Como está |
|---|---|
| Camadas | Domain (regras + eventos) / Application (MediatR + FluentValidation) / Infrastructure / Api (Minimal APIs) |
| Banco | PostgreSQL via EF Core (Npgsql), retry de conexão transitória |
| Cache | Redis como decorator do repositório (cache-aside + invalidação), desligável |
| Eventos de domínio | Agregado levanta evento -> **Outbox** na mesma transação -> dispatcher publica |
| Mensageria | Interface genérica `IMessageBroker`; provider por config: **RabbitMQ, Azure Service Bus, Amazon SQS** ou InMemory (MassTransit por baixo) |
| Auth de entrada | OAuth2/OIDC JWT Bearer; perfis hierárquicos **Admin > Operator > Viewer** por policy |
| APIs internas | OAuth2 client credentials com token cacheado + **retry** (backoff + jitter) + **circuit breaker** + timeout |
| Testes | xUnit + Moq + FluentAssertions, citando o REQ da spec |
| Erros | Middleware global: ProblemDetails genérico, detalhe interno só no log (REQ-ERR-001) |
| Specs | OpenSpec: spec viva, changes com proposal/design/tasks, templates e exemplo concluído |
| Local | docker-compose (api + postgres + redis + rabbitmq; LocalStack p/ SQS via profile) |

## Rodar

Pré-requisitos: .NET 10 SDK e Docker.

```bash
# Opção A — tudo no Docker (broker InMemory por padrão)
docker compose up --build

# Opção B — só a infra no Docker, API local
docker compose up -d postgres redis rabbitmq
dotnet run --project src/SpecDrivenTemplate.Api
```

API em `http://localhost:5080`. OpenAPI (dev): `/openapi/v1.json`.
Health: `/health/live` e `/health/ready`.

> Sem migration ainda, a API cria o schema direto (`EnsureCreated`) para você
> rodar de imediato. Antes de ir além do estudo, gere a migration inicial:
>
> ```bash
> dotnet tool install --global dotnet-ef
> dotnet ef migrations add Initial \
>   --project src/SpecDrivenTemplate.Infrastructure \
>   --startup-project src/SpecDrivenTemplate.Api
> ```
>
> Com migration presente, a subida passa a usar `Migrate()` automaticamente.

## Testar os perfis (dev, sem IdP)

Em Development, `POST /auth/dev-token` emite JWT local com os perfis pedidos
(travado por ambiente + `Auth:DevTokensEnabled`; nunca ligue fora de dev):

```bash
TOKEN=$(curl -s -X POST http://localhost:5080/auth/dev-token \
  -H 'Content-Type: application/json' \
  -d '{"user":"heitor","roles":["Operator"]}' | python3 -c 'import sys,json;print(json.load(sys.stdin)["access_token"])')

# Operator cria pedido
curl -s -X POST http://localhost:5080/orders \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"customerId":"11111111-1111-1111-1111-111111111111","items":[{"sku":"SKU-1","quantity":2,"unitPrice":10.50}]}'

# Viewer lê; cancelar exige Admin (Operator recebe 403)
curl -s http://localhost:5080/orders -H "Authorization: Bearer $TOKEN"
```

Endpoints: `POST /orders` (Operator+), `GET /orders/{id}` e `GET /orders`
(Viewer+), `POST /orders/{id}/cancel` (Admin), `GET /customers/{id}/internal`
(Viewer+, chama a API interna configurada).

## Trocar o broker (só configuração)

```jsonc
// appsettings.json ou variáveis de ambiente Messaging__Provider etc.
"Messaging": { "Provider": "RabbitMq" }   // InMemory | RabbitMq | ServiceBus | Sqs
```

- **RabbitMq**: `Messaging__RabbitMqHost`, usuário/senha (compose já sobe o broker;
  management em `http://localhost:15672`).
- **ServiceBus**: `Messaging__ServiceBusConnectionString` (secret, fora do repo).
- **Sqs**: região + credenciais AWS; em dev, `docker compose --profile sqs up`
  e `Messaging__SqsServiceUrl=http://localhost:4566`.

Nenhum handler muda: todos publicam via `IMessageBroker`, e o caminho real é
evento de domínio -> Outbox -> dispatcher -> broker -> consumer.

## Auth de verdade (produção)

Configure o IdP e o modo dev some sozinho:

```bash
Auth__Authority=https://login.seu-idp.com   # Entra ID, Keycloak, Auth0...
Auth__Audience=spec-driven-template
```

Perfis vêm da claim `roles` (também aceita `role`/`ClaimTypes.Role`).
Keycloak entrega em `realm_access.roles`: mapeie com claim action no
`AuthSetup` se for o seu IdP.

## API interna (OAuth2 + resiliência)

```bash
InternalApi__BaseUrl=https://api-interna.empresa.local
InternalApi__TokenUrl=https://login.empresa.local/oauth2/token
InternalApi__ClientId=...
InternalApi__ClientSecret=...   # user-secrets ou variável de ambiente
InternalApi__Scope=api-interna.read
```

Retry (3 tentativas, backoff exponencial + jitter), circuit breaker
(50% de falha em 30s abre por 30s) e timeouts (5s/tentativa, 20s total)
ficam em `Infrastructure/DependencyInjection.cs` (`ConfigureResilience`) —
ajuste pelo SLO da dependência, não no escuro.

## Spec-Driven Development

Leia `docs/spec-driven-workflow.md`. Resumo: mudança de comportamento nasce
em `openspec/changes/<nome>/` (proposal -> spec delta -> design -> tasks),
implementa tarefa a tarefa com teste citando o REQ, e fecha fundindo o delta
na spec viva. Exemplo concluído: `openspec/changes/add-order-cancellation/`.
Decisões estruturais em `docs/adr/`.

## Convenções de código

SOLID, Clean Code e segregação são regra do template, não gosto pessoal —
detalhe e checklist em `docs/code-conventions.md`. Resumo: um tipo por
arquivo, interface separada da implementação, **classe parcial por método**
em services e repositórios (`OrderRepository.GetByIdAsync.cs`,
`CachedOrderRepository.Update.cs`, `CreateOrderHandler.Handle.cs`) e pastas
por responsabilidade (Commands/Queries/Dtos/Events, Persistence/Caching/
Messaging/InternalApi). O `AGENTS.md`/`CLAUDE.md` manda o agente seguir isso.

## Testes

```bash
dotnet test
```

Cobrem domínio, handler/validator, decorator de cache, mapeamento da Outbox,
token OAuth2 cacheado e hierarquia de perfis.

## Usar como template do `dotnet new`

```bash
dotnet new install .
dotnet new sdd-clean -n MeuServico -o MeuServico
```

O nome `SpecDrivenTemplate` é substituído em pastas, namespaces e arquivos.

## Estrutura

```
openspec/                  specs vivas, changes e templates (SDD)
docs/                      workflow SDD + ADRs
src/
  *.Domain/                agregado Order, eventos de domínio (sem dependências)
  *.Application/           commands/queries, validators, interfaces (broker, cache, repo)
  *.Infrastructure/        EF/Postgres, Redis, MassTransit, Outbox, HTTP resiliente
  *.Api/                   Minimal APIs, policies por perfil, ProblemDetails, health
tests/
  *.UnitTests/             xUnit + Moq + FluentAssertions
docker-compose.yml         api + postgres + redis + rabbitmq (+ LocalStack)
```

## Decisões que você talvez queira mudar

- **MassTransit atrás da interface**: trocar de broker vira config e você ganha
  retry/DLQ do transporte. Se preferir SDK puro (RabbitMQ.Client etc.),
  implemente `IMessageBroker` três vezes e apague o MassTransit — handlers não mudam.
- **Polling da Outbox em 5s**: simples e suficiente para começar; meça antes
  de otimizar.
- **Cache só na leitura por Id**: lista cacheada costuma custar mais em
  invalidação do que economiza.
