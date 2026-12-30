# Proposal

## Why

Operadores e administradores precisam aplicar descontos percentuais comerciais em pedidos existentes (entre 0% e 30%), refletindo o abatimento diretamente no cálculo do total do pedido e notificando outros serviços via evento de integração confiável. Hoje o agregado `Order` calcula o total apenas como a soma dos itens, sem suporte a desconto nem publicação desse evento.

## What Changes

- Adicionar propriedade `DiscountPercentage` (padrão `0`) e comportamento `Order.ApplyDiscount(decimal percentage)` no agregado `Order`:
  - Aceita percentuais no intervalo inclusivo `[0, 30]` (`0%` a `30%`).
  - Aplicado antes do cálculo do total: `Subtotal = soma(Quantity * UnitPrice)` e `Total = Subtotal * (1 - DiscountPercentage / 100)` (arredondado para 2 casas decimais).
  - Rejeita aplicação de desconto em pedido com status `Cancelled` (`DomainException` -> `422`).
  - Reaplicação em pedido ativo substitui o percentual anterior (inclusive `0%` para remover o desconto).
  - Levanta o evento de domínio `OrderDiscountAppliedDomainEvent`.
- Expor endpoint `POST /orders/{id}/discount` protegido pela policy `Operator` (permite `Operator` e `Admin`; rejeita `Viewer` com `403` e não autenticado com `401`), retornando `200 OK` com o `OrderDto` atualizado (incluindo `DiscountPercentage`) ou `404 Not Found` se o pedido não existir.
- Adicionar validação de entrada (`ApplyOrderDiscountValidator`) retornando `400 Bad Request` para `OrderId` vazio ou `DiscountPercentage` fora de `[0, 30]`.
- Adicionar `DiscountPercentage` ao `OrderDto` (adição retrocompatível) e ao `CachedOrderSnapshot` + `Order.Restore(...)`, preservando invalidação de cache na escrita (`REQ-CACHE-002`).
- Mapear `OrderDiscountAppliedDomainEvent` em `OutboxEventMapper` para o contrato versionado `OrderDiscountAppliedIntegrationEvent`, garantindo persistência na Outbox na mesma transação (`REQ-EVT-001`).
- Persistir coluna `discount_percentage` na tabela `orders` via EF Core (`OrderConfiguration`).

### Fora de escopo

- Aplicar desconto diretamente na criação do pedido (`POST /orders` permanece criando pedidos com `DiscountPercentage = 0`, sem alterar `OrderCreatedIntegrationEvent`).
- Desconto em valor monetário fixo, desconto por item individual ou cupons promocionais.
- Histórico de auditoria de múltiplos descontos aplicados sequencialmente.
- Consumidores externos do evento `OrderDiscountAppliedIntegrationEvent`.

## Capabilities

### New Capabilities

<!-- Nenhuma nova capacidade top-level; o comportamento pertence à capacidade existente `orders`. -->

### Modified Capabilities

- `orders`: Adiciona requisitos de aplicação de desconto percentual em pedidos existentes (`REQ-ORD-005`), cálculo do total com desconto aplicado antes do total, restrição de perfil (`Operator`/`Admin`), bloqueio em pedidos cancelados e publicação do evento `OrderDiscountAppliedIntegrationEvent` via Outbox.

## Impact

- **Domain (`SpecDrivenTemplate.Domain`)**: `Order` (`DiscountPercentage`, `Subtotal`, `Total`, `Order.ApplyDiscount.cs`, `Order.Restore.cs`) e novo evento `OrderDiscountAppliedDomainEvent`.
- **Application (`SpecDrivenTemplate.Application`)**: `ApplyOrderDiscountCommand`, `ApplyOrderDiscountValidator`, `ApplyOrderDiscountHandler` (partial), `OrderDiscountAppliedIntegrationEvent`, adição de `DiscountPercentage` em `OrderDto` e request DTO `ApplyOrderDiscountRequest` (ou body do endpoint).
- **Infrastructure (`SpecDrivenTemplate.Infrastructure`)**: `OrderConfiguration` (coluna `DiscountPercentage` `numeric(5,2)` com default `0`), `CachedOrderSnapshot` (inclui `DiscountPercentage`), `OutboxEventMapper.ToIntegrationEvent.cs` e `OutboxEventMapper.KnownTypes.cs`.
- **Api (`SpecDrivenTemplate.Api`)**: `OrderEndpoints.MapApplyOrderDiscount.cs` registrado em `OrderEndpoints.cs` com `.RequireAuthorization(AuthorizationPolicies.Operator)`.
- **Banco de dados**: Nova coluna `DiscountPercentage` na tabela `orders` (default `0`, retrocompatível com registros existentes; exige migration caso o ambiente utilize migrations EF Core, ou aplicada automaticamente por `EnsureCreatedAsync` em ambiente sem migrations).
- **APIs e Eventos**: Novo endpoint sem quebra; campo aditivo `discountPercentage` em `OrderDto`; novo contrato de integração `OrderDiscountAppliedIntegrationEvent` (V1).

