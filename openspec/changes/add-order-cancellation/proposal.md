# Proposal — add-order-cancellation (exemplo já implementado)

## Por quê
Pedidos criados por engano precisavam ser cancelados sem apagar o registro,
e outros serviços precisavam saber do cancelamento.

## O quê muda
- `POST /orders/{id}/cancel`, somente Admin.
- Evento `OrderCancelledIntegrationEvent` publicado via Outbox.

## Fora de escopo
- Estorno/pagamento, cancelamento parcial de itens.

## Impacto
- APIs: endpoint novo, sem quebra. Eventos: contrato novo. Banco: sem migration
  (status já existia). Perfis: somente Admin cancela.
