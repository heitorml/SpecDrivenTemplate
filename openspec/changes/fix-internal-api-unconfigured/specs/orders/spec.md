# Spec Delta — orders

## ADDED Requirements

### Requirement: REQ-INT-002 — API interna não configurada responde 503 genérico
Quando a configuração OAuth2 da API interna (`TokenUrl`, `ClientId` ou `ClientSecret`) estiver ausente, em branco ou com `TokenUrl` inválida, `GET /customers/{id}/internal` SHALL responder `503 Service Unavailable` com `ProblemDetails` genérico (incluindo `traceId`), nunca `500 Internal Server Error`, sem expor chaves, valores ou detalhes internos na resposta HTTP e sem disparar chamadas HTTP externas.

#### Scenario: TokenUrl ausente ou em branco responde 503 ProblemDetails genérico
- **GIVEN** um usuário autenticado com perfil `Viewer` ou superior e `InternalApi:TokenUrl` ausente ou em branco
- **WHEN** `GET /customers/{id}/internal` é chamado
- **THEN** o sistema responde `503 Service Unavailable` com `Content-Type` `application/problem+json`, `ProblemDetails` genérico contendo `status = 503`, `title`, `detail` seguro e `traceId`
- **AND** a resposta não contém `TokenUrl`, `ClientId`, `ClientSecret`, `InternalApi`, tipo de exceção ou mensagem interna
- **AND** nenhuma chamada HTTP externa (token ou API interna) é executada

#### Scenario: TokenUrl inválida responde 503 ProblemDetails genérico
- **GIVEN** um usuário autenticado com perfil `Viewer` ou superior e `InternalApi:TokenUrl` configurada com valor que não é uma URI absoluta HTTP/HTTPS válida (por exemplo, caminho relativo ou texto inválido)
- **WHEN** `GET /customers/{id}/internal` é chamado
- **THEN** o sistema responde `503 Service Unavailable` com `ProblemDetails` genérico contendo `traceId`, nunca `500`
- **AND** a resposta não expõe o valor configurado nem detalhes da falha de configuração
- **AND** nenhuma chamada HTTP externa é executada

#### Scenario: ClientId ausente ou em branco responde 503 ProblemDetails genérico
- **GIVEN** um usuário autenticado com perfil `Viewer` ou superior, `InternalApi:TokenUrl` válida, `InternalApi:ClientSecret` preenchido e `InternalApi:ClientId` ausente ou em branco
- **WHEN** `GET /customers/{id}/internal` é chamado
- **THEN** o sistema responde `503 Service Unavailable` com `ProblemDetails` genérico contendo `traceId`, nunca `500`
- **AND** a resposta não expõe `ClientId` nem qualquer chave ou valor de configuração
- **AND** nenhuma chamada HTTP externa é executada

#### Scenario: ClientSecret ausente ou em branco responde 503 ProblemDetails genérico
- **GIVEN** um usuário autenticado com perfil `Viewer` ou superior, `InternalApi:TokenUrl` válida, `InternalApi:ClientId` preenchido e `InternalApi:ClientSecret` ausente ou em branco
- **WHEN** `GET /customers/{id}/internal` é chamado
- **THEN** o sistema responde `503 Service Unavailable` com `ProblemDetails` genérico contendo `traceId`, nunca `500`
- **AND** a resposta não expõe `ClientSecret` nem qualquer chave ou valor de configuração
- **AND** nenhuma chamada HTTP externa é executada

#### Scenario: Configuração OAuth2 completa preserva comportamento existente
- **GIVEN** `InternalApi:TokenUrl` (URI absoluta HTTP/HTTPS válida), `InternalApi:ClientId` e `InternalApi:ClientSecret` devidamente configurados
- **WHEN** uma chamada à API interna solicita um access token
- **THEN** o fluxo normal de obtenção e cache de token client-credentials (`REQ-INT-001`) é executado sem alterações

