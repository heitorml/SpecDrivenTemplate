# Tasks — add-order-cancellation (exemplo concluído)

- [x] 1. Spec: REQ-ORD-004 em `openspec/specs/orders/spec.md`
- [x] 2. Domain: `Order.Cancel()` + `OrderCancelledDomainEvent` — teste: `OrderTests.Cancel_*`
- [x] 3. Application: `CancelOrderCommand/Handler` — teste: `Cancel_NotFound_ReturnsFalse`
- [x] 4. Infrastructure: mapeamento na Outbox + invalidação de cache no `Update`
- [x] 5. Api: `POST /orders/{id}/cancel` com policy Admin
- [x] 6. Sem migration
- [x] 7. Delta fundido na spec viva de Orders
