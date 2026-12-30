# Design — add-order-discount

## Context

Veja [proposal.md](proposal.md) para motivação e escopo, e [specs/orders/spec.md](specs/orders/spec.md) para os requisitos comportamentais (`REQ-ORD-005` a `REQ-ORD-008`).

Estado atual da codebase:
- **Domain**: `Order` (`SpecDrivenTemplate.Domain/Orders/Order.cs`) é `sealed partial`, possui `Items`, `Status` (`Created` / `Cancelled`) e calcula `Total => Items.Sum(i => i.Quantity * i.UnitPrice)`. Métodos ficam em arquivos parciais (`Order.Create.cs`, `Order.Cancel.cs`, `Order.Restore.cs`).
- **Application**: Commands MediatR validados por FluentValidation via `ValidationBehavior` (`400` no `ExceptionMiddleware`). Exceções `DomainException` viram `422` no `ExceptionMiddleware`.
- **Infrastructure**: `OrderConfiguration` mapeia `orders` e ignora `Total` e `DomainEvents`. `UnitOfWork.SaveChangesAsync` converte `DomainEvents` via `OutboxEventMapper.ToIntegrationEvent` e grava em `OutboxMessages` na mesma transação. `CachedOrderRepository` usa `CachedOrderSnapshot` + `Order.Restore(...)` e invalida a chave `orders:{id}` no `Update`.
- **Api**: `OrderEndpoints` usa arquivos parciais por rota e `AuthorizationPolicies.Operator` (hierarquia `Admin > Operator > Viewer`).

Restrições obrigatórias (`AGENTS.md` e `docs/code-conventions.md`): Clean Architecture estrita, um tipo por arquivo, interface separada da implementação, classe `partial` com um arquivo por método em agregados/handlers/repositórios/endpoints, eventos sempre via `OutboxEventMapper`.

## Goals / Non-Goals

**Goals:**
- Encapsular toda regra de desconto e cálculo de total no agregado `Order`, mantendo invariantes protegidas independentemente da camada chamadora.
- Garantir atomicidade entre atualização do pedido e gravação de `OrderDiscountAppliedIntegrationEvent` na Outbox via `UnitOfWork`.
- Manter compatibilidade com o cache-aside (`CachedOrderSnapshot` e invalidação em `Update`) e com clientes existentes de `OrderDto` e `OrderCreatedIntegrationEvent`.
- Seguir 100% as convenções de segregação de arquivos e rastreabilidade `REQ-ORD-005`..`REQ-ORD-008`.

**Non-Goals:**
- Alterar o fluxo ou contrato de `POST /orders` / `OrderCreatedIntegrationEvent`.
- Implementar consumer de `OrderDiscountAppliedIntegrationEvent`.
- Persistir histórico de descontos anteriores ou cupons.

## Decisions

| Decisão | Alternativas consideradas | Por que esta |
|---|---|---|
| **Cálculo computado no domínio (`Subtotal` + `Total`)**: `Subtotal => Items.Sum(i => i.Quantity * i.UnitPrice)` e `Total => Math.Round(Subtotal * (1m - DiscountPercentage / 100m), 2, MidpointRounding.AwayFromZero)` | Persistir `Total` em coluna própria na tabela `orders` | `Total` já é ignorado em `OrderConfiguration`; mantê-lo derivado de `Items` e `DiscountPercentage` elimina risco de divergência entre colunas e garante que o desconto seja sempre aplicado antes do fechamento do total. `MidpointRounding.AwayFromZero` segue arredondamento comercial padrão. |
| **Constantes de faixa no domínio (`MinDiscountPercentage = 0m`, `MaxDiscountPercentage = 30m`) + dupla barreira (FluentValidation + Domain)** | Validar intervalo apenas no `FluentValidation` ou apenas no `Order.ApplyDiscount` | Evita números mágicos (`docs/code-conventions.md`), devolve `400` para erro de entrada na borda HTTP (`REQ-ORD-006`) e ainda protege o invariante no domínio (`DomainException` -> `422`) caso `Order.ApplyDiscount` seja invocado fora do pipeline HTTP. |
| **Reaplicação sobrescreve `DiscountPercentage` e sempre emite `OrderDiscountAppliedDomainEvent`** | Bloquear reaplicação com `422` ou suprimir evento quando percentual não muda | Alinhado à decisão do usuário: permite ajustar ou remover desconto (`0%`) em pedidos ativos de forma simples; `EventId` garante idempotência nos consumidores. |
| **Endpoint `POST /orders/{id:guid}/discount` com `ApplyOrderDiscountRequest(decimal DiscountPercentage)` retornando `200 OK` (`OrderDto`) ou `404`** | `PATCH /orders/{id}` genérico ou `204 No Content` | Segue o padrão explícito de ação de `POST /orders/{id}/cancel`, mantém o `id` exclusivamente na rota (evita conflito rota vs. body) e devolve o `OrderDto` recalculado poupando um `GET` extra ao cliente. Policy `AuthorizationPolicies.Operator` cobre `Operator` e `Admin` (`REQ-ORD-007`). |
| **Payload do contrato `OrderDiscountAppliedIntegrationEvent(Guid OrderId, decimal DiscountPercentage, decimal Total)`** | Publicar apenas `(OrderId, DiscountPercentage)` | Consumidores downstream geralmente precisam do novo `Total` sem acoplamento síncrono via HTTP para consultar o pedido. Contrato nasce na V1; mudanças futuras gerarão V2. |
| **Coluna `DiscountPercentage` `decimal` `NOT NULL` com default `0` no banco (`HasDefaultValue(0m)` + `ValueGeneratedNever()` no EF e `defaultValue: 0m` + backfill na migration) e `CachedOrderSnapshot` com valor default `0m`** | Tornar a coluna `nullable` ou criar tabela separada `order_discounts` | Coluna `nullable` quebra o invariante de domínio (todo pedido sempre tem um percentual definido, iniciando em `0%`) e exige checagens defensivas extras. Declarar `NOT NULL` com `HasDefaultValue(0m)` no EF + `defaultValue: 0m` e backfill para `0` na migration garante integridade no banco e compatibilidade com registros pré-existentes. Além disso, adicionar `ValueGeneratedNever()` evita o comportamento do EF Core de omitir colunas com `HasDefaultValue(0m)` quando o valor em memória é o sentinela CLR `0m` — eliminando regressões de `SqlState 23502` (`NOT NULL violation`) no `POST /orders` mesmo em bancos onde a coluna já exista sem `DEFAULT`. O default `0m` em `CachedOrderSnapshot` preserva desserialização de snapshots antigos no Redis. |
| **Transição de `EnsureCreated` para migrations sem auto-baseline em código** | Implementar detecção/baseline automático no startup (`Program.cs`) | Mantém o startup simples e previsível (`MigrateAsync()` padrão do EF Core), evitando heurísticas frágeis sobre o estado de schemas pré-existentes. Bancos criados previamente via `EnsureCreated` (sem `"__EFMigrationsHistory"`) precisam de baseline explícito da migration inicial ou reset do volume em dev; caso contrário, a subida falha explicitamente com PostgreSQL `42P07` (`relation "orders" already exists`). |

### Onde cada peça mora (seguindo `docs/code-conventions.md`)

- **Domain (`SpecDrivenTemplate.Domain/Orders/`)**
  - `Order.cs`: constantes `MinDiscountPercentage = 0m` e `MaxDiscountPercentage = 30m`, propriedade `public decimal DiscountPercentage { get; private set; }`, `Subtotal` e `Total` recalculado.
  - `Order.ApplyDiscount.cs`: método parcial `ApplyDiscount(decimal discountPercentage)` validando status `Cancelled` e faixa `[0, 30]`, atualizando `DiscountPercentage` e chamando `Raise(new OrderDiscountAppliedDomainEvent(Id, DiscountPercentage, Total))`.
  - `Order.Restore.cs`: adicionar parâmetro opcional `decimal discountPercentage = 0m` para reidratação fiel sem quebrar chamadores existentes.
  - `OrderDiscountAppliedDomainEvent.cs`: `public sealed record OrderDiscountAppliedDomainEvent(Guid OrderId, decimal DiscountPercentage, decimal Total) : DomainEventBase;`.
- **Application (`SpecDrivenTemplate.Application/Orders/`)**
  - `Commands/ApplyOrderDiscountCommand.cs`: `public sealed record ApplyOrderDiscountCommand(Guid Id, decimal DiscountPercentage) : IRequest<OrderDto?>;`
  - `Commands/ApplyOrderDiscountValidator.cs`: valida `Id` não vazio e `DiscountPercentage` `InclusiveBetween(Order.MinDiscountPercentage, Order.MaxDiscountPercentage)`.
  - `Commands/ApplyOrderDiscountHandler.cs` + `Commands/ApplyOrderDiscountHandler.Handle.cs`: busca pedido, retorna `null` se não existir, chama `order.ApplyDiscount(request.DiscountPercentage)`, `_repository.Update(order)`, `await _unitOfWork.SaveChangesAsync(cancellationToken)` e retorna `OrderDto.From(order)`.
  - `Dtos/ApplyOrderDiscountRequest.cs`: `public sealed record ApplyOrderDiscountRequest(decimal DiscountPercentage);`
  - `Dtos/OrderDto.cs`: adiciona `decimal DiscountPercentage` (preenchido por `OrderDto.From(order)`).
  - `Events/OrderDiscountAppliedIntegrationEvent.cs`: implementa `IIntegrationEvent` com `OrderId`, `DiscountPercentage`, `Total`, `EventId`, `OccurredAt`.
- **Infrastructure (`SpecDrivenTemplate.Infrastructure/`)**
  - `Persistence/OrderConfiguration.cs`: `builder.Property(o => o.DiscountPercentage).HasColumnType("numeric(5,2)").HasDefaultValue(0m).ValueGeneratedNever().IsRequired();` e `builder.Ignore(o => o.Subtotal);`.
  - `Persistence/Migrations/`: migrations EF Core `Initial` (schema anterior) e `AddOrderDiscountPercentage` adicionando `"DiscountPercentage"` (`numeric(5,2)`, `nullable: false`, `defaultValue: 0m`) com backfill explícito para pedidos já existentes (`UPDATE orders SET "DiscountPercentage" = 0 WHERE "DiscountPercentage" IS NULL;`).
  - `Caching/CachedOrderSnapshot.cs`: adiciona `decimal DiscountPercentage = 0m` em `From(Order)` e repassa para `Order.Restore(...)` em `ToOrder()`.
  - `Messaging/OutboxEventMapper.ToIntegrationEvent.cs`: novo case mapeando `OrderDiscountAppliedDomainEvent` -> `OrderDiscountAppliedIntegrationEvent` preservando `EventId` e `OccurredAt`.
  - `Messaging/OutboxEventMapper.KnownTypes.cs`: registra `typeof(OrderDiscountAppliedIntegrationEvent).FullName!`.
- **Api (`SpecDrivenTemplate.Api/Endpoints/`)**
  - `OrderEndpoints.MapApplyOrderDiscount.cs`: `POST /{id:guid}/discount` com `.RequireAuthorization(AuthorizationPolicies.Operator)`.
  - `OrderEndpoints.cs`: registra `orders.MapApplyOrderDiscount();`.

## Risks / Trade-offs

- **[Cache hit seguido de escrita em entidade detached]** → Quando `CachedOrderRepository.GetByIdAsync` retorna um `Order` reidratado via `Order.Restore(...)`, a instância não está rastreada pelo `AppDbContext`; `OrderRepository.Update` chama `_db.Orders.Update(order)`. Em `OrderConfiguration`, `Items` usa `OwnsMany` com shadow key `Id` (que fica `0` na instância restaurada), podendo causar conflito/duplicação ao salvar alterações vindas do cache se o `Update` marcar itens como novos. → **Mitigação**: Na implementação, validar/testar o cenário de atualização após leitura e, se necessário, manter o padrão atual ou assegurar que a escrita carregue a entidade rastreada sem corromper `order_items` (sem vazar EF para a Application).
- **[Entradas antigas no Redis durante deploy]** → Snapshots serializados antes da mudança não têm `DiscountPercentage`. → **Mitigação**: Parâmetro `decimal DiscountPercentage = 0m` no record `CachedOrderSnapshot` garante desserialização compatível via `System.Text.Json`.
- **[Precisão decimal informada pelo cliente]** → Coluna `numeric(5,2)` armazena até 2 casas decimais; se o cliente enviar mais de 2 casas (ex.: `12.345`), o banco arredondaria diferentemente do cálculo em memória. → **Mitigação**: Restringir/alinhar escala no validator (`PrecisionScale(5, 2, ignoreTrailingZeros: true)`) ou arredondar explicitamente apenas se desejado; recomenda-se documentar que percentuais suportam até 2 casas decimais (`numeric(5,2)`), garantindo total coerência entre memória, evento e Postgres.
- **[Concorrência entre cancelamento e aplicação de desconto]** → Operações simultâneas no mesmo pedido podem disputar o último estado. → **Mitigação**: `ExceptionMiddleware` já mapeia `DbUpdateConcurrencyException` para `409 Conflict` caso controle otimista seja habilitado no futuro; fora disso, cada operação roda na sua transação com Outbox atômica.

## Migration Plan

1. Versionar o schema com migrations EF Core em `src/SpecDrivenTemplate.Infrastructure/Persistence/Migrations/`:
   - `Initial`: cria `orders`, `order_items` e `outbox_messages` (estado anterior à change).
   - `AddOrderDiscountPercentage`: adiciona `"DiscountPercentage"` na tabela `orders` como `numeric(5,2)`, `nullable: false`, `defaultValue: 0m`, com backfill explícito (`UPDATE orders SET "DiscountPercentage" = 0 WHERE "DiscountPercentage" IS NULL;`) garantindo valor `0` para pedidos já existentes e `DEFAULT 0` para inserções futuras. Nunca usar coluna nullable.
2. Com migrations presentes, `Program.cs` passa a executar `db.Database.MigrateAsync()` automaticamente na subida em ambientes novos ou já versionados.
3. **Bancos criados previamente via `EnsureCreated` (sem `"__EFMigrationsHistory"`):** como `Program.cs` passa a executar `MigrateAsync()`, subir a aplicação contra um banco já criado via `EnsureCreated` **falha com PostgreSQL `42P07` (`relation "orders" already exists`)** ao tentar rodar a migration `Initial`. É obrigatório escolher uma das opções abaixo antes de subir a API:
   - **Em dev (reset do volume):** recriar o volume do Postgres (`docker compose down -v`) para aplicar todas as migrations do zero.
   - **Preservando dados existentes (baseline da migration inicial):** criar a tabela `"__EFMigrationsHistory"` e registrar a migration inicial (`20261230194900_Initial`) como já aplicada para que `MigrateAsync()` execute apenas `AddOrderDiscountPercentage`:
     ```sql
     CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
         "MigrationId" character varying(150) NOT NULL,
         "ProductVersion" character varying(32) NOT NULL,
         CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
     );
     INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
     VALUES ('20261230194900_Initial', '9.0.1')
     ON CONFLICT ("MigrationId") DO NOTHING;
     ```
4. Rollback: reverter a migration `AddOrderDiscountPercentage` (`Down` remove a coluna `"DiscountPercentage"`) e o deploy da aplicação.

