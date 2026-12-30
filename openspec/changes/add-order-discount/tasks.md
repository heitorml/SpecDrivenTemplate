# Tasks — add-order-discount

> Regra: tarefa só fecha com o teste dela verde e com o ID do requisito (`REQ-ORD-005`..`REQ-ORD-008`) citado em comentário no teste.

## 1. Domain

- [x] 1.1 Criar `OrderDiscountAppliedDomainEvent.cs`, adicionar `MinDiscountPercentage` (`0m`), `MaxDiscountPercentage` (`30m`), `DiscountPercentage`, `Subtotal` e atualizar o cálculo de `Total` (`Math.Round(Subtotal * (1m - DiscountPercentage / 100m), 2, MidpointRounding.AwayFromZero)`) em `Order.cs`, atualizar `Order.Restore.cs` (parâmetro opcional `discountPercentage = 0m`) e criar `Order.ApplyDiscount.cs` (regras de faixa `[0, 30]`, máximo de 2 casas decimais, bloqueio em `Cancelled`, substituição de desconto anterior e emissão de `OrderDiscountAppliedDomainEvent` inclusive para `0%`). Verificar com testes unitários em `OrderTests` cobrindo desconto válido, limites `0%` (validando emissão do evento com percentual `0`) e `30%`, reaplicação/remoção, arredondamento de meio centavo (`subtotal 10.05`, `10%` -> `total 9.05` via `MidpointRounding.AwayFromZero`), faixa inválida, mais de 2 casas decimais e pedido cancelado (citando `REQ-ORD-005`, `REQ-ORD-006`, `REQ-ORD-008`) via `dotnet test --filter OrderTests`.

## 2. Application

- [x] 2.1 Criar `OrderDiscountAppliedIntegrationEvent.cs` em `Application/Orders/Events/`, criar `ApplyOrderDiscountRequest.cs` em `Application/Orders/Dtos/` e adicionar `DiscountPercentage` em `OrderDto.cs` (`OrderDto.From(order)`). Verificar compilação com `dotnet build` e manter testes existentes verdes via `dotnet test --filter CreateOrderHandlerTests`.
- [x] 2.2 Criar `ApplyOrderDiscountCommand.cs`, `ApplyOrderDiscountValidator.cs` (validando `Id` não vazio e `DiscountPercentage` em `[0, 30]` com no máximo 2 casas decimais) e a classe parcial `ApplyOrderDiscountHandler.cs` + `ApplyOrderDiscountHandler.Handle.cs` (orquestrando `GetByIdAsync`, `order.ApplyDiscount`, `Update` e `SaveChangesAsync`, retornando `OrderDto?`). Verificar com testes unitários em `ApplyOrderDiscountHandlerTests` cobrindo sucesso, desconto `0%`, pedido inexistente (`null`) e falhas de validação (`< 0`, `> 30`, mais de 2 casas decimais como `10.123`, `Id` vazio), citando `REQ-ORD-005`, `REQ-ORD-006` e `REQ-ORD-008`, via `dotnet test --filter ApplyOrderDiscountHandlerTests`.

## 3. Infrastructure

- [x] 3.1 Atualizar `OrderConfiguration.cs` (mapear `DiscountPercentage` como `numeric(5,2)` obrigatório com default `0m` e ignorar `Subtotal`) e `CachedOrderSnapshot.cs` (incluir `DiscountPercentage = 0m` no snapshot e repassar para `Order.Restore`). Verificar com testes em `CachedOrderRepositoryTests` garantindo preservação de `DiscountPercentage`/`Total` no cache hit/miss e invalidação de cache no `Update` (citando `REQ-ORD-008`, `REQ-CACHE-001`, `REQ-CACHE-002`) via `dotnet test --filter CachedOrderRepositoryTests`.
- [x] 3.2 Atualizar `OutboxEventMapper.ToIntegrationEvent.cs` e `OutboxEventMapper.KnownTypes.cs` para mapear `OrderDiscountAppliedDomainEvent` para `OrderDiscountAppliedIntegrationEvent` preservando `EventId` e `OccurredAt`. Verificar com teste `OutboxEventMapperTests.OrderDiscountApplied_MapsToIntegrationEvent_PreservingEventId` (citando `REQ-ORD-008` e `REQ-EVT-001`) via `dotnet test --filter OutboxEventMapperTests`.

## 4. Api

- [x] 4.1 Criar `OrderEndpoints.MapApplyOrderDiscount.cs` mapeando `POST /orders/{id:guid}/discount` com `.RequireAuthorization(AuthorizationPolicies.Operator)` (retornando `200 OK` com `OrderDto` ou `404 Not Found`) e registrá-lo em `OrderEndpoints.cs`. Verificar autorização dos perfis `Operator`/`Admin`/`Viewer` em `AuthorizationPoliciesTests` (citando `REQ-ORD-007` e `REQ-AUTH-001`) e compilação/rotas da API via `dotnet test --filter AuthorizationPoliciesTests`.

## 5. Verificação integrada e conformidade

- [x] 5.1 Executar `dotnet test` na solução inteira (todos os testes verdes), validar o checklist de `docs/code-conventions.md` (um tipo por arquivo, classes `partial` por método, fronteiras Clean Architecture e erros via `ExceptionMiddleware` conforme `REQ-ERR-001`) e confirmar estratégia de schema/migration para a coluna `DiscountPercentage`.

## 6. Correção de persistência de pedido sem desconto (REQ-ORD-005 — SqlState 23502)

- [x] 6.1 Atualizar `OrderConfiguration.cs` mantendo `DiscountPercentage` como `numeric(5,2)` `NOT NULL` com `HasDefaultValue(0m)` e adicionando `ValueGeneratedNever()` (para o EF sempre gravar `0m` explicitamente no `INSERT` sem omitir a coluna quando o valor é o default CLR `0m`), e criar as migrations EF Core em `Infrastructure/Persistence/Migrations/` (`Initial` + `AddOrderDiscountPercentage` com `nullable: false`, `defaultValue: 0m` e backfill de `0` para pedidos já existentes).
- [x] 6.2 Adicionar teste de regressão citando `REQ-ORD-005` (`OrderPersistenceTests` em `tests/SpecDrivenTemplate.UnitTests/Infrastructure/` + validação em `OrderTests`/`CreateOrderHandlerTests`) provando que criar pedido sem desconto nasce com `DiscountPercentage = 0`, `Total = Subtotal`, e que o mapeamento EF/DDL + `INSERT` configuram coluna `NOT NULL` com `DEFAULT 0` e gravam `0` explicitamente (sem omitir nem enviar `NULL`).
- [x] 6.3 Executar `dotnet test` na solução inteira e confirmar todos os testes verdes.

## Workflow follow-up

- Fundir o delta de `openspec/changes/add-order-discount/specs/orders/spec.md` na spec viva `openspec/specs/orders/spec.md`.
- Arquivar a change `add-order-discount` após revisão e conclusão de todas as tarefas.

