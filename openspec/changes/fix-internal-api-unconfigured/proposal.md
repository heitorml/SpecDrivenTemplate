# Proposal

## Why

Atualmente, quando a configuração OAuth2 da API interna (`InternalApi:TokenUrl`, `InternalApi:ClientId` ou `InternalApi:ClientSecret`) não está preenchida — cenário padrão ao rodar com `appsettings.json` sem segredos configurados — chamar `GET /customers/{id}/internal` faz o `OAuth2TokenProvider` tentar enviar uma requisição HTTP com URI vazia ou credenciais em branco. Com `TokenUrl` vazio, o `HttpClient` lança `InvalidOperationException`, que cai no ramo genérico do `ExceptionMiddleware` e responde `500 Internal Server Error` em vez de sinalizar indisponibilidade da dependência (`503`); com `ClientId` ou `ClientSecret` vazios e `TokenUrl` preenchido, a aplicação ainda dispara chamadas HTTP e retries desnecessários. O comportamento esperado para uma dependência externa/interna não configurada é falhar de forma controlada com `503 Service Unavailable` em `ProblemDetails` genérico, sem nunca retornar `500` nem expor detalhes da configuração faltante ao cliente.

## What Changes

- Estabelecer o requisito `REQ-INT-002`: na ausência (nulo, vazio ou somente espaços) de `InternalApi:TokenUrl`, `InternalApi:ClientId` ou `InternalApi:ClientSecret` — ou quando `InternalApi:TokenUrl` não for uma URI absoluta HTTP/HTTPS válida — qualquer chamada à API interna (como `GET /customers/{id}/internal`) deve falhar imediatamente antes de qualquer chamada HTTP externa e responder `503 Service Unavailable` em `ProblemDetails` genérico (`application/problem+json`).
- Garantir alinhamento estrito com `REQ-ERR-001`: a resposta `503` nunca retorna `500` e nunca expõe nomes de chaves (`InternalApi`, `TokenUrl`, `ClientId`, `ClientSecret`), URLs internas, tipos de exceção ou mensagens internas no corpo HTTP; o diagnóstico completo fica somente no log do servidor correlacionado pelo `traceId`.
- Preservar o comportamento existente quando a API interna está devidamente configurada (`REQ-INT-001`: obtenção/cache de token client-credentials, retry, circuit breaker e timeout).
- Adicionar testes de regressão cobrindo a ausência/invalidade de `TokenUrl`, `ClientId` e `ClientSecret`, tanto no provedor de token quanto no pipeline de tratamento de erro / endpoint `GET /customers/{id}/internal`.

### Fora de escopo

- Impedir o startup da aplicação (*fail-fast* na inicialização) quando `InternalApi` não estiver configurada — a API deve continuar subindo normalmente para os demais endpoints (`/orders`, `/health/*`).
- Alteração de autorização (`Viewer`), rota ou contrato de resposta de sucesso/não encontrado (`200`/`404`) de `GET /customers/{id}/internal`.
- Mudanças nos parâmetros de resiliência (`ConfigureResilience`) ou no contrato de `InternalApiOptions`.

## Capabilities

### New Capabilities

<!-- Nenhuma nova capacidade top-level; `REQ-INT-001` e `REQ-ERR-001` já vivem na spec existente `orders`. -->

### Modified Capabilities

- `orders`: Adiciona `REQ-INT-002` definindo que, sem `InternalApi` `TokenUrl`/`ClientId`/`ClientSecret` configurados, `GET /customers/{id}/internal` responde `503 Service Unavailable` com `ProblemDetails` genérico, nunca `500`, sem expor a configuração faltante e sem disparar chamadas HTTP externas.

## Impact

- **Infrastructure (`SpecDrivenTemplate.Infrastructure`)**: validação de `InternalApiOptions` (`TokenUrl`, `ClientId`, `ClientSecret`) em `OAuth2TokenProvider` antes de acionar o `HttpClient` `"oauth-token"`, lançando exceção dedicada de indisponibilidade por ausência de configuração.
- **Api (`SpecDrivenTemplate.Api`)**: atualização de `ExceptionMiddleware.MapToProblem` para mapear a exceção de API interna não configurada para `503 Service Unavailable` genérico (mesmo `ProblemDetails` seguro usado para dependência indisponível em `REQ-ERR-001`).
- **Tests (`SpecDrivenTemplate.UnitTests`)**: novos testes unitários e de regressão citando `REQ-INT-002` (e `REQ-ERR-001`) em `OAuth2TokenProviderTests`, `ExceptionMiddlewareTests` e teste de regressão de ponta a ponta no pipeline de `GET /customers/{id}/internal` (`InternalCustomerApiClient` + `OAuth2ClientCredentialsHandler` + `OAuth2TokenProvider` + `ExceptionMiddleware`).
- **APIs / Banco / Mensageria**: sem breaking change de contrato HTTP, sem alterações em banco de dados, cache ou eventos de integração.

