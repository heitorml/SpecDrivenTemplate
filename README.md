# SpecDrivenTemplate - Em evolução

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
>
> **Atenção ao migrar um banco criado via `EnsureCreated`:** bancos criados
> antes da primeira migration não possuem a tabela `"__EFMigrationsHistory"`.
> Ao subir a API com migrations nesse banco, o `Migrate()` falha com
> PostgreSQL **`42P07` (`relation "orders" already exists`)**. Nesse caso:
> - **Em dev:** resete o volume do Postgres (`docker compose down -v`) para
>   aplicar as migrations do zero; ou
> - **Para preservar dados:** faça o **baseline** da migration inicial criando
>   `"__EFMigrationsHistory"` e inserindo o `MigrationId` da `Initial` antes de
>   subir a API, permitindo que apenas as migrations seguintes sejam aplicadas.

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

## Passo a passo: SDD com a extensão do Antigravity no Visual Studio

O mesmo fluxo funciona dentro do Visual Studio (2022 17.14+ ou 2026), sem
precisar do app/CLI do Antigravity nem do Claude Code: quem manda é o
repositório (`AGENTS.md` com as regras + skills em `.agents/skills/`), a
extensão é só a janela do agente, com diff inline para revisar antes de aplicar.

### 1. Instale a extensão (uma vez)

No Visual Studio: **Extensions > Manage Extensions**, busque
**Google Antigravity** (publisher Google), baixe, feche o Visual Studio para o
VSIX terminar de instalar e reabra. A janela do Antigravity aparece como aba
ao lado do Solution Explorer (atalho: **Ctrl + \**, solte, **Ctrl + Alt + L**).
O login é com a conta Google (plano gratuito serve).

### 2. Gere o projeto e inicialize o OpenSpec

```powershell
dotnet new install .\SpecDrivenTemplate   # caminho da pasta do template
cd $env:USERPROFILE\source\repos
dotnet new sdd-clean -n MeuSistema -o MeuSistema
cd MeuSistema
git init; git add .; git commit -m "chore: template SDD inicial"
npm install -g @fission-ai/openspec@latest   # uma vez, requer Node.js 22.20+
openspec init --scope project --tools antigravity
git add .; git commit -m "chore: skills do OpenSpec para Antigravity"
```

O `openspec init` cria `openspec/config.yaml` e as skills
`openspec-propose`, `openspec-apply-change` e `openspec-archive-change` em
`.agents/skills/`. Versione essas pastas: `.template.config/` (só na fonte do
template), `docs/`, `openspec/`, `.agents/skills/`, `AGENTS.md` e
`.env.example` fazem parte do produto — o `.gitignore` já está ajustado para
isso (fora ficam `bin/`, `obj/`, `.vs/`, `.env` e segredos).

### 3. Abra a solution e confira se o agente leu as regras

Abra `MeuSistema.slnx` (a raiz aberta precisa ser a do projeto, onde estão
`AGENTS.md` e `openspec/`) e pergunte no chat da extensão:

```
Quais são as regras obrigatórias deste projeto segundo o AGENTS.md?
```

Se ele responder "sem spec, sem código", leitura prévia da spec viva,
proposal -> spec delta -> design -> tasks e teste citando o `REQ-...`, está
tudo carregado.

### 4. Proponha a change (sem código ainda)

```
/openspec-propose adicionar desconto percentual ao pedido, aplicado antes
do cálculo do total, somente Operator ou Admin podem aplicar, entre 0% e
30%, pedido cancelado não aceita desconto, evento OrderDiscountApplied
publicado via Outbox
```

Se o comando com barra não aparecer no autocomplete da extensão, peça em
linguagem natural: *"Use a skill openspec-propose para criar uma change com o
seguinte escopo: ..."*. O efeito é o mesmo.

Ele cria `openspec/changes/<nome>/` com `proposal.md`, `design.md`,
`tasks.md` e o delta da spec — e nenhum código é tocado.

### 5. Revise a spec antes de autorizar

Esta é a etapa onde o SDD ganha o jogo. No delta da spec, confira:

- Cada regra virou requisito com ID (`REQ-...`) e cenário Given/When/Then,
  incluindo os casos de erro (ex.: acima de 30% -> `400`, pedido cancelado
  -> `422`, Viewer -> `403`, sem token -> `401`).
- Detalhes que o agente não pode escolher por você estão escritos: modo de
  arredondamento (`MidpointRounding.AwayFromZero`), precisão aceita do
  percentual (máx. 2 casas decimais), o que acontece ao aplicar `0%`.
- Evento de domínio, contrato de integração e Outbox na mesma transação;
  invalidação de cache quando a leitura precisa refletir a mudança.
- `tasks.md` manda criar arquivos no padrão do template (partial por método,
  interface separada) e teste citando o REQ.

Achou furo? Peça o ajuste **só na spec** ("antes de aplicar, ajuste apenas a
spec da change... sem escrever código") e revise o diff. Corrigir spec é
muito mais barato que corrigir código.

### 6. Aplique, teste e arquive

Numa **conversa nova** com o agente (contexto limpo, ele relê a spec do zero):

```
/openspec-apply-change add-order-discount
```

Observe o diff: arquivos novos em partial por método, migração do EF se
precisar, testes citando os REQs — e nenhuma alteração na spec durante o
apply (se ele quiser mudar requisito no meio, pare e volte para a spec).
Depois, no terminal integrado:

```powershell
dotnet test
```

Passando tudo, feche a change e commite spec + código + testes juntos:

```
/openspec-archive-change add-order-discount
```

```powershell
git add .
git commit -m "feat(orders): desconto percentual (REQ-ORD-005..008)"
```

O archive funde o delta na spec viva em `openspec/specs/` — é ela que o
próximo agente (ou você daqui a seis meses) vai ler antes de mexer no código.

> Guia completo com Claude Code e Antigravity (app/CLI):
> `docs/openspec-claude-antigravity.md`.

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
