# Spec viva — Orders

> Esta é a spec vigente. Changes propõem deltas; ao concluir, o delta é fundido aqui.
> Cada requisito tem ID estável e o teste que o prova.

## REQ-ORD-001 — Criar pedido
O sistema SHALL criar um pedido com pelo menos um item, calcular o total
e levantar o evento de domínio `OrderCreated`, publicado como
`OrderCreatedIntegrationEvent` via Outbox.

- **Given** um Operator autenticado e um comando com itens válidos
- **When** `POST /orders` é chamado
- **Then** responde `201` com o pedido, total = soma(quantidade × preço)
- **And** uma linha é gravada na Outbox na mesma transação

Prova: `OrderTests.Create_WithValidItems_*`, `CreateOrderHandlerTests.Handle_ValidCommand_*`

## REQ-ORD-002 — Pedido sem itens é rejeitado
O sistema SHALL rejeitar pedido sem itens com erro de validação (`400`).

- **Given** um comando com `items` vazio
- **When** `POST /orders` é chamado
- **Then** responde `400` ProblemDetails, nada é persistido

Prova: `OrderTests.Create_WithoutItems_Throws`, `CreateOrderHandlerTests.Validator_WithoutItems_Fails`

## REQ-ORD-003 — Item inválido é rejeitado
Quantidade SHALL ser maior que zero, preço SHALL ser >= 0 e SKU é obrigatório.

Prova: `OrderTests.Item_WithZeroQuantity_Throws`

## REQ-ORD-004 — Cancelar pedido (somente Admin)
O sistema SHALL permitir cancelamento apenas ao perfil Admin, levantando
`OrderCancelled`. Cancelar pedido já cancelado SHALL falhar (`422`).
Pedido inexistente SHALL responder `404`.

Prova: `OrderTests.Cancel_*`, `CreateOrderHandlerTests.Cancel_NotFound_ReturnsFalse`

## REQ-CACHE-001 — Leitura por Id com cache-aside
`GET /orders/{id}` SHALL consultar o Redis antes do Postgres e popular o
cache em caso de miss, com TTL configurável (`Cache:OrderTtlSeconds`).

Prova: `CachedOrderRepositoryTests.GetById_CacheHit_*`, `..._CacheMiss_*`

## REQ-CACHE-002 — Escrita invalida o cache
Atualizar um pedido SHALL invalidar sua chave no Redis.

Prova: `CachedOrderRepositoryTests.Update_InvalidatesCache`

## REQ-EVT-001 — Evento de domínio vira contrato de integração
Todo evento de domínio publicável SHALL ter mapeamento explícito para um
evento de integração versionado, preservando o `EventId` (idempotência).

Prova: `OutboxEventMapperTests.OrderCreated_MapsToIntegrationEvent_*`

## REQ-AUTH-001 — Perfis hierárquicos
Admin SHALL acessar tudo; Operator, leitura e escrita; Viewer, somente leitura.
Sem token válido: `401`. Com token sem perfil suficiente: `403`.

Prova: `AuthorizationPoliciesTests.Hierarchy_IsRespected`

## REQ-INT-001 — Chamada interna com OAuth2 e resiliência
Chamadas a APIs internas SHALL usar access token client-credentials cacheado
até perto da expiração, com retry (backoff exponencial + jitter), circuit
breaker e timeout configurados.

Prova: `OAuth2TokenProviderTests.GetAccessToken_CachesUntilExpiry`

## REQ-ERR-001 — Erro nunca expõe detalhe interno
Toda exceção SHALL ser tratada pelo middleware global e respondida como
ProblemDetails genérico (status, título, mensagem segura, traceId).
Mensagem original, tipo da exceção, stack trace, SQL e host interno
SHALL ficar somente no log do servidor. Exceções: validação (`400`, com o
campo) e regra de domínio (`422`, mensagem de negócio). Dependência
indisponível/circuit breaker SHALL responder `503` sem nomear a dependência;
concorrência, `409`; timeout, `504`; o resto, `500` genérico.

Prova: `ExceptionMiddlewareTests.*`
