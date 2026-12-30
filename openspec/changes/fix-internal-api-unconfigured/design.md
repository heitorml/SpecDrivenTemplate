# Design — fix-internal-api-unconfigured

## Context

Veja [proposal.md](proposal.md) para motivação e escopo, e [specs/orders/spec.md](specs/orders/spec.md) para o requisito comportamental (`REQ-INT-002`).

Estado atual da codebase:
- **Configuração (`src/SpecDrivenTemplate.Api/appsettings.json` e `Infrastructure/Options/InternalApiOptions.cs`)**: `InternalApi` define `BaseUrl` (`"http://localhost:5999"`), `TokenUrl` (`""`), `ClientId` (`""`), `ClientSecret` (`""`) e `Scope` (`""`).
- **Pipeline HTTP da API interna (`Infrastructure/DependencyInjection.AddInternalApi.cs`)**:
  - `IInternalCustomerApiClient` (`InternalCustomerApiClient`) usa `HttpClient` com `OAuth2ClientCredentialsHandler` (externo) e `AddStandardResilienceHandler(ConfigureResilience)` (interno).
  - `OAuth2ClientCredentialsHandler.SendAsync` chama `OAuth2TokenProvider.GetAccessTokenAsync`.
  - `OAuth2TokenProvider.GetAccessTokenAsync` cria `new HttpRequestMessage(HttpMethod.Post, opts.TokenUrl)` e envia via `IHttpClientFactory.CreateClient("oauth-token")` (que não possui `BaseAddress` e tem `AddStandardResilienceHandler`).
  - Quando `TokenUrl` está vazio, `client.SendAsync` lança `InvalidOperationException` (URI relativa sem `BaseAddress`); quando `TokenUrl` é inválido, lança `UriFormatException`; quando apenas `ClientId` ou `ClientSecret` está vazio, ainda dispara POST HTTP + retries com credenciais inválidas.
- **Tratamento global de erros (`Api/Middleware/ExceptionMiddleware.*.cs`)**:
  - `MapToProblem` converte `BrokenCircuitException`, `TimeoutRejectedException` e `HttpRequestException` em `503 Service Unavailable` com `ProblemDetails` genérico (`"Serviço temporariamente indisponível"` / `"Uma dependência necessária está indisponível no momento. Tente novamente em instantes."` + `traceId`).
  - `InvalidOperationException` e `UriFormatException` caem no fallback `_ => 500 Internal Server Error`.
  - `InvokeAsync` registra o erro completo (`_logger.LogError(ex, ...)`) com `traceId` para qualquer `problem.Status >= 500` (incluindo `503`), nunca escrevendo detalhes da exceção no corpo HTTP (`REQ-ERR-001`).

Restrições (`AGENTS.md` e `docs/code-conventions.md`): Clean Architecture, um tipo por arquivo, classe `partial` com um arquivo por método em services/handlers/middleware, e erro HTTP sempre via `ExceptionMiddleware`.

## Goals / Non-Goals

**Goals:**
- Falhar imediatamente (sem chamadas HTTP, sem retries e sem aguardar `_gate`) quando `InternalApi:TokenUrl`, `InternalApi:ClientId` ou `InternalApi:ClientSecret` não estiverem configurados ou quando `TokenUrl` não for uma URI absoluta HTTP/HTTPS válida.
- Mapear essa condição no `ExceptionMiddleware` para `503 Service Unavailable` com o mesmo `ProblemDetails` genérico de dependência indisponível (`REQ-ERR-001`), garantindo que nunca retorne `500` nem exponha chaves ou valores de configuração na resposta.
- Registrar nos logs do servidor (correlacionados pelo `traceId`) apenas os nomes das chaves faltantes/inválidas — nunca valores de configuração ou segredos.
- Cobrir a correção com testes unitários e de regressão citando `REQ-INT-002` (e `REQ-ERR-001`), sem adicionar novos pacotes NuGet nem dependências externas.

**Non-Goals:**
- Falhar a inicialização da aplicação (*fail-fast* no startup) quando `InternalApi` não estiver configurada.
- Alterar a validação ou o comportamento de `InternalApi:BaseUrl`, `InternalApi:Scope`, autorização (`Viewer`) ou parâmetros de resiliência (`ConfigureResilience`).
- Alterar `CustomerEndpoints.MapInternalCustomer.cs` (o endpoint continua apenas traduzindo HTTP e delegando para `IInternalCustomerApiClient`).

## Decisions

| Decisão | Alternativas consideradas | Por que esta |
|---|---|---|
| **Validar `TokenUrl`, `ClientId` e `ClientSecret` em `OAuth2TokenProvider` antes de adquirir `_gate` e antes de chamar `IHttpClientFactory`** | Validar no startup (`ValidateOnStart`); validar no `CustomerEndpoints`; validar no `OAuth2ClientCredentialsHandler` | Validar no startup derrubaria a API em dev/ambientes sem integração interna configurada. Validar no endpoint acoplaria a camada Api a detalhes OAuth2 de infraestrutura. Validar em `OAuth2TokenProvider` protege qualquer cliente interno que consuma tokens, evita lock desnecessário e impede qualquer requisição HTTP ou ciclo de retry. |
| **Criar exceção tipada `InternalApiNotConfiguredException` em `Infrastructure/InternalApi/` e mapeá-la para `503` em `ExceptionMiddleware.MapToProblem.cs`** | Lançar `HttpRequestException`; mapear `InvalidOperationException` para `503`; retornar `503` direto no endpoint | `HttpRequestException` é semanticamente incorreta (nenhuma chamada HTTP ocorreu) e é alvo de retry/circuit breaker no `HttpStandardResilienceOptions`. Mapear `InvalidOperationException` para `503` mascararia bugs reais da aplicação. Retornar `503` no endpoint duplicaria o contrato de `ProblemDetails` e furaria a governança central de `REQ-ERR-001`. A exceção dedicada mantém semântica clara nos logs, não dispara retries e reutiliza exatamente o mesmo `Problem(503, ...)` do middleware. |
| **Validar `TokenUrl` com `Uri.TryCreate(opts.TokenUrl, UriKind.Absolute, out var tokenUri)` exigindo esquema `http` ou `https`** | Verificar apenas `string.IsNullOrWhiteSpace(opts.TokenUrl)` | Um valor preenchido porém malformado ou relativo (ex.: `"/oauth/token"` ou `"invalido"`) ainda faria `HttpRequestMessage`/`HttpClient` lançar `UriFormatException` ou `InvalidOperationException` -> `500`. Validar URI absoluta HTTP/HTTPS garante `503` consistente em qualquer configuração inválida de `TokenUrl`. |
| **Mensagem interna da exceção lista apenas os nomes das chaves ausentes/inválidas (nunca valores)** | Incluir o valor lido de `TokenUrl`/`ClientId` na mensagem da exceção | Mesmo que a resposta HTTP nunca exponha a exceção, evitar interpolar valores na mensagem previne vazamento acidental de segredos ou credenciais até mesmo nos logs do servidor. |
| **Segregar método auxiliar de validação em arquivo parcial `OAuth2TokenProvider.ValidateConfiguration.cs`** | Colocar toda a lógica inline em `OAuth2TokenProvider.GetAccessTokenAsync.cs` | Segue `docs/code-conventions.md` (classe `partial`, um método por arquivo) mantendo `GetAccessTokenAsync` curto e legível. |

### Onde cada peça mora

- **Infrastructure (`SpecDrivenTemplate.Infrastructure/InternalApi/`)**
  - `InternalApiNotConfiguredException.cs` *(novo)*: `public sealed class InternalApiNotConfiguredException(string message) : Exception(message);` (um tipo por arquivo).
  - `OAuth2TokenProvider.ValidateConfiguration.cs` *(novo)*: método parcial privado `ValidateConfiguration(InternalApiOptions options)` que valida:
    - `TokenUrl` preenchido e URI absoluta `http`/`https` (senão registra `"InternalApi:TokenUrl"` na lista de pendências);
    - `ClientId` preenchido (senão registra `"InternalApi:ClientId"`);
    - `ClientSecret` preenchido (senão registra `"InternalApi:ClientSecret"`).
    - Se houver qualquer pendência, lança `InternalApiNotConfiguredException` citando apenas os nomes das chaves pendentes; caso contrário retorna o `Uri` validado para uso em `HttpRequestMessage`.
  - `OAuth2TokenProvider.GetAccessTokenAsync.cs` *(alterado)*: chama `var tokenUri = ValidateConfiguration(_options.Value);` no início do fluxo (antes de criar o `HttpRequestMessage` / enviar HTTP; também antes do `_gate` para falhar imediatamente quando sem cache e sem configuração) e passa `tokenUri` ao `new HttpRequestMessage(HttpMethod.Post, tokenUri)`.
- **Api (`SpecDrivenTemplate.Api/Middleware/`)**
  - `ExceptionMiddleware.MapToProblem.cs` *(alterado)*: adiciona `InternalApiNotConfiguredException` ao padrão `503 Service Unavailable`:
    `BrokenCircuitException or TimeoutRejectedException or HttpRequestException or InternalApiNotConfiguredException => new Problem(StatusCodes.Status503ServiceUnavailable, ...)`.
- **Tests (`tests/SpecDrivenTemplate.UnitTests/`)**
  - `Infrastructure/OAuth2TokenProviderTests.cs`: casos `[Theory]` para `TokenUrl` (vazio, espaços, relativa, esquema não-HTTP), `ClientId` (vazio, espaços) e `ClientSecret` (vazio, espaços), além de tudo vazio simultaneamente, verificando `InternalApiNotConfiguredException`, `0` chamadas no `StubHttpMessageHandler` e ausência de segredos na mensagem da exceção; manter teste existente `GetAccessToken_CachesUntilExpiry` verde.
  - `Api/ExceptionMiddlewareTests.cs`: teste garantindo que `InternalApiNotConfiguredException` responde `503`, `Content-Type` `application/problem+json`, JSON `ProblemDetails` com `status = 503`, `title`, `detail` genérico e `traceId`, sem expor `InternalApi`, `TokenUrl`, `ClientId`, `ClientSecret` ou nome da exceção.
  - `Api/InternalCustomerEndpointRegressionTests.cs` *(novo)*: teste de regressão cobrindo a cadeia real (`ExceptionMiddleware` -> execução do fluxo de `GET /customers/{id}/internal` com `InternalCustomerApiClient` -> `OAuth2ClientCredentialsHandler` -> `OAuth2TokenProvider` usando `InternalApiOptions` sem `TokenUrl`/`ClientId`/`ClientSecret`), provando resposta `503` `ProblemDetails` genérico (nunca `500`), `traceId` presente, ausência de vazamento de configuração e `0` chamadas HTTP externas.

## Risks / Trade-offs

- **[Token em cache em memória sobrevive a remoção dinâmica de configuração]** → Se a aplicação receber `TokenUrl`/`ClientId`/`ClientSecret` válidos, cachear o token e depois tiver a configuração removida em tempo de execução, retornar o cache antes de validar esconderia a ausência de configuração até o token expirar. → **Mitigação**: executar `ValidateConfiguration(_options.Value)` no início de `GetAccessTokenAsync` (antes da checagem de `_accessToken` em cache), garantindo resposta imediata e consistente; `IOptions<InternalApiOptions>` é singleton na configuração padrão e a validação custa apenas checagens de string e `Uri.TryCreate`.
- **[`Api` referencia `InternalApiNotConfiguredException` da `Infrastructure`]** → Cria uma referência de tipo adicional em `ExceptionMiddleware.MapToProblem.cs`. → **Mitigação**: a camada `Api` já é a raiz de composição e já referencia `Infrastructure` e exceções de infraestrutura no `ExceptionMiddleware` (`DbUpdateConcurrencyException`, `BrokenCircuitException`, `TimeoutRejectedException`, `HttpRequestException`); Domain e Application permanecem 100% isoladas.
- **[`BaseUrl` inválida/vazia fora do escopo de `REQ-INT-002`]** → `DependencyInjection.AddInternalApi.cs` executa `new Uri(opts.BaseUrl)` ao configurar o cliente tipado, mas `appsettings.json` já fornece default `"http://localhost:5999"`. → **Mitigação**: documentado explicitamente como fora de escopo nesta change para não inventar requisito além do solicitado (`TokenUrl`/`ClientId`/`ClientSecret`).

## Migration Plan

Sem alteração de schema de banco, cache, eventos de integração ou contrato de configuração. Deploy e rollback são puramente de código, sem passos manuais de migração.

