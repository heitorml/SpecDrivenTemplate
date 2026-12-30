# Spec Delta — orders

## ADDED Requirements

### Requirement: REQ-ORD-005 — Aplicar desconto percentual ao pedido
O sistema SHALL permitir aplicar um desconto percentual entre `0%` e `30%` (inclusive, com no máximo 2 casas decimais) a um pedido existente não cancelado via `POST /orders/{id}/discount`, aplicando o desconto antes do cálculo do total com arredondamento para 2 casas decimais via `MidpointRounding.AwayFromZero`, substituindo eventual desconto anterior e retornando `200 OK` com o pedido atualizado (`discountPercentage` e `total`) ou `404 Not Found` se o pedido não existir. Todo pedido recém-criado sem desconto aplicado SHALL nascer e ser persistido com `discountPercentage = 0` e `total = subtotal`.

#### Scenario: Pedido recém-criado nasce com desconto 0
- **GIVEN** nenhum desconto aplicado
- **WHEN** um pedido é criado via `POST /orders`
- **THEN** `discountPercentage = 0` e `total = subtotal`, sem erro de persistência (coluna `NOT NULL` com default `0`)

#### Scenario: Aplicar desconto válido em pedido existente
- **GIVEN** um pedido existente com status `Created` e itens cujo subtotal é `100.00`
- **WHEN** um usuário autorizado chama `POST /orders/{id}/discount` com `discountPercentage` igual a `15`
- **THEN** o sistema responde `200 OK` com `discountPercentage` igual a `15` e `total` igual a `85.00`

#### Scenario: Aplicar desconto máximo permitido (30%)
- **GIVEN** um pedido existente com status `Created` e subtotal `200.00`
- **WHEN** um usuário autorizado aplica `discountPercentage` igual a `30`
- **THEN** o sistema responde `200 OK` com `discountPercentage` igual a `30` e `total` igual a `140.00`

#### Scenario: Substituir desconto existente por novo percentual
- **GIVEN** um pedido existente com status `Created`, subtotal `200.00` e desconto atual de `10%`
- **WHEN** um usuário autorizado aplica `discountPercentage` igual a `25`
- **THEN** o sistema substitui o percentual anterior, respondendo `200 OK` com `discountPercentage` igual a `25` e `total` igual a `150.00`

#### Scenario: Remover desconto aplicando 0%
- **GIVEN** um pedido existente com status `Created`, subtotal `200.00` e desconto atual de `20%`
- **WHEN** um usuário autorizado aplica `discountPercentage` igual a `0`
- **THEN** o sistema responde `200 OK` com `discountPercentage` igual a `0` e `total` igual a `200.00`

#### Scenario: Arredondamento de meio centavo com MidpointRounding.AwayFromZero
- **GIVEN** um pedido existente com status `Created` e subtotal `10.05`
- **WHEN** um usuário autorizado aplica `discountPercentage` igual a `10`
- **THEN** o total exato (`9.045`) é arredondado para 2 casas decimais via `MidpointRounding.AwayFromZero`, respondendo `200 OK` com `discountPercentage` igual a `10` e `total` igual a `9.05`

#### Scenario: Pedido inexistente retorna 404
- **GIVEN** nenhum pedido existe para o identificador informado
- **WHEN** um usuário autorizado chama `POST /orders/{id}/discount` com `discountPercentage` igual a `10`
- **THEN** o sistema responde `404 Not Found`

### Requirement: REQ-ORD-006 — Rejeitar desconto inválido ou em pedido cancelado
O sistema SHALL rejeitar percentuais de desconto menores que `0%`, maiores que `30%` ou com mais de 2 casas decimais com erro de validação (`400 Bad Request` ProblemDetails) e SHALL rejeitar qualquer tentativa de aplicar desconto em pedido com status `Cancelled` com erro de regra de domínio (`422 Unprocessable Entity` ProblemDetails), sem alterar o pedido nem publicar eventos.

#### Scenario: Percentual negativo é rejeitado
- **GIVEN** um pedido existente com status `Created`
- **WHEN** um usuário autorizado envia `discountPercentage` igual a `-1` em `POST /orders/{id}/discount`
- **THEN** o sistema responde `400 Bad Request` ProblemDetails sem alterar o pedido

#### Scenario: Percentual acima de 30% é rejeitado
- **GIVEN** um pedido existente com status `Created`
- **WHEN** um usuário autorizado envia `discountPercentage` igual a `30.01` em `POST /orders/{id}/discount`
- **THEN** o sistema responde `400 Bad Request` ProblemDetails sem alterar o pedido

#### Scenario: Percentual com mais de 2 casas decimais é rejeitado
- **GIVEN** um pedido existente com status `Created`
- **WHEN** um usuário autorizado envia `discountPercentage` igual a `10.123` em `POST /orders/{id}/discount`
- **THEN** o sistema responde `400 Bad Request` ProblemDetails sem alterar o pedido

#### Scenario: Pedido cancelado não aceita desconto
- **GIVEN** um pedido existente com status `Cancelled`
- **WHEN** um usuário autorizado envia `discountPercentage` igual a `10` em `POST /orders/{id}/discount`
- **THEN** o sistema responde `422 Unprocessable Entity` ProblemDetails com mensagem de regra de negócio, sem alterar o pedido nem gravar evento na Outbox

### Requirement: REQ-ORD-007 — Controle de acesso para aplicação de desconto
O sistema SHALL restringir a operação `POST /orders/{id}/discount` apenas aos perfis `Operator` e `Admin`, negando acesso ao perfil `Viewer` (`403 Forbidden`) e a requisições sem autenticação válida (`401 Unauthorized`).

#### Scenario: Operator pode aplicar desconto
- **GIVEN** um usuário autenticado com perfil `Operator` e um pedido existente com status `Created`
- **WHEN** chama `POST /orders/{id}/discount` com percentual válido
- **THEN** a requisição é autorizada e processada com sucesso (`200 OK`)

#### Scenario: Admin pode aplicar desconto
- **GIVEN** um usuário autenticado com perfil `Admin` e um pedido existente com status `Created`
- **WHEN** chama `POST /orders/{id}/discount` com percentual válido
- **THEN** a requisição é autorizada e processada com sucesso (`200 OK`)

#### Scenario: Viewer é bloqueado ao aplicar desconto
- **GIVEN** um usuário autenticado apenas com perfil `Viewer`
- **WHEN** chama `POST /orders/{id}/discount`
- **THEN** o sistema responde `403 Forbidden`

#### Scenario: Requisição não autenticada é bloqueada
- **GIVEN** uma requisição sem token JWT válido
- **WHEN** chama `POST /orders/{id}/discount`
- **THEN** o sistema responde `401 Unauthorized`

### Requirement: REQ-ORD-008 — Publicação do evento OrderDiscountApplied via Outbox e invalidação de cache
Ao aplicar qualquer desconto válido (inclusive `0%`), o sistema SHALL levantar o evento de domínio `OrderDiscountApplied`, mapeá-lo para o contrato de integração versionado `OrderDiscountAppliedIntegrationEvent` preservando o `EventId` e gravá-lo na Outbox na mesma transação da atualização do pedido, além de invalidar o cache do pedido para que leituras subsequentes retornem o desconto e o total atualizados.

#### Scenario: Evento OrderDiscountApplied gravado na Outbox na mesma transação
- **GIVEN** um pedido existente com status `Created` e subtotal `100.00`
- **WHEN** um desconto válido de `10%` é aplicado
- **THEN** uma mensagem do tipo `OrderDiscountAppliedIntegrationEvent` contendo `OrderId`, `DiscountPercentage = 10` e `Total = 90.00`, preservando o `EventId` do evento de domínio, é persistida na Outbox na mesma transação

#### Scenario: Aplicar 0% também publica OrderDiscountApplied com percentual 0
- **GIVEN** um pedido existente com status `Created`, subtotal `100.00` e desconto atual de `10%`
- **WHEN** um usuário autorizado aplica `discountPercentage` igual a `0`
- **THEN** uma mensagem do tipo `OrderDiscountAppliedIntegrationEvent` contendo `OrderId`, `DiscountPercentage = 0` e `Total = 100.00`, preservando o `EventId` do evento de domínio, é persistida na Outbox na mesma transação

#### Scenario: Leitura após aplicação de desconto reflete valores atualizados
- **GIVEN** um pedido previamente presente no cache com `discountPercentage = 0`
- **WHEN** um desconto de `20%` é aplicado via `POST /orders/{id}/discount`
- **THEN** a chave do pedido no cache é invalidada e `GET /orders/{id}` passa a retornar `discountPercentage = 20` e o `total` recalculado

