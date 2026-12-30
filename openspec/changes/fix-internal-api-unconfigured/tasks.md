# Tasks — fix-internal-api-unconfigured

> Regra: tarefa só fecha com o teste dela verde e com o ID do requisito (`REQ-INT-002`, além de `REQ-INT-001`/`REQ-ERR-001` quando aplicável) citado em comentário no teste.

## 1. Infrastructure — Validação de configuração da API interna

- [ ] 1.1 Criar `InternalApiNotConfiguredException.cs` e o arquivo parcial `OAuth2TokenProvider.ValidateConfiguration.cs` em `src/SpecDrivenTemplate.Infrastructure/InternalApi/`, atualizando `OAuth2TokenProvider.GetAccessTokenAsync.cs` para validar `TokenUrl` (obrigatório e URI absoluta HTTP/HTTPS), `ClientId` (obrigatório) e `ClientSecret` (obrigatório) antes de adquirir `_gate` ou chamar o `HttpClient` `"oauth-token"`, listando apenas os nomes das chaves ausentes/inválidas na exceção (nunca valores/segredos). Verificar com testes unitários em `tests/SpecDrivenTemplate.UnitTests/Infrastructure/OAuth2TokenProviderTests.cs` (citando `REQ-INT-002` e mantendo `REQ-INT-001`) cobrindo `TokenUrl` vazio/espaços/relativo/esquema não-HTTP, `ClientId` vazio/espaços, `ClientSecret` vazio/espaços e todos vazios, garantindo `InternalApiNotConfiguredException`, `0` chamadas HTTP no `StubHttpMessageHandler` e ausência de segredos na mensagem da exceção via `dotnet test --filter OAuth2TokenProviderTests`.

## 2. Api — Mapeamento para 503 ProblemDetails genérico

- [ ] 2.1 Atualizar `src/SpecDrivenTemplate.Api/Middleware/ExceptionMiddleware.MapToProblem.cs` para mapear `InternalApiNotConfiguredException` para `503 Service Unavailable` usando o mesmo `ProblemDetails` genérico de dependência indisponível (sem expor nomes/valores de configuração ou tipo da exceção; log completo preservado no servidor com `traceId` via `InvokeAsync`). Verificar com teste unitário em `tests/SpecDrivenTemplate.UnitTests/Api/ExceptionMiddlewareTests.cs` (citando `REQ-INT-002` e `REQ-ERR-001`) confirmando status `503`, `Content-Type` `application/problem+json`, `status = 503`, `title`, `detail` genérico, `traceId` e ausência de `InternalApi`/`TokenUrl`/`ClientId`/`ClientSecret`/`InternalApiNotConfiguredException` no corpo via `dotnet test --filter ExceptionMiddlewareTests`.

## 3. Regressão ponta a ponta e verificação completa

- [ ] 3.1 Criar teste de regressão em `tests/SpecDrivenTemplate.UnitTests/Api/InternalCustomerEndpointRegressionTests.cs` (citando `REQ-INT-002` e `REQ-ERR-001`) exercitando a cadeia real de `GET /customers/{id}/internal` (`ExceptionMiddleware` + `InternalCustomerApiClient` + `OAuth2ClientCredentialsHandler` + `OAuth2TokenProvider`) com `InternalApiOptions` sem `TokenUrl`/`ClientId`/`ClientSecret` (incluindo os casos parciais em que apenas um dos campos falta ou `TokenUrl` é inválida), garantindo resposta `503 Service Unavailable` com `ProblemDetails` genérico e `traceId` (nunca `500`), sem expor a configuração faltante e com `0` chamadas HTTP externas. Verificar via `dotnet test --filter InternalCustomerEndpointRegressionTests`.
- [ ] 3.2 Executar `dotnet test` na solução inteira (todos os testes verdes, incluindo `OAuth2TokenProviderTests.GetAccessToken_CachesUntilExpiry` de `REQ-INT-001`) e revisar conformidade com `docs/code-conventions.md` (um tipo por arquivo, método parcial separado em `OAuth2TokenProvider.ValidateConfiguration.cs`, sem alteração indevida nas camadas Domain/Application).

## Workflow follow-up

- Fundir o delta de `openspec/changes/fix-internal-api-unconfigured/specs/orders/spec.md` na spec viva `openspec/specs/orders/spec.md`.
- Arquivar a change `fix-internal-api-unconfigured` após revisão e conclusão de todas as tarefas.

