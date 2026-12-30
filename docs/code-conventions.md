# Convenções de código — SOLID, Clean Code e segregação

Estas regras valem para humano e para agente de IA. Elas existem para o
código continuar navegável quando o sistema crescer: você acha qualquer
método pelo nome do arquivo, sem abrir arquivo de 800 linhas.

## 1. Um tipo por arquivo
Nada de interface + implementação, nem duas classes, no mesmo arquivo.
O nome do arquivo é o nome do tipo: `IOrderRepository.cs`,
`OrderRepository.cs`, `OrderCreatedDomainEvent.cs`.

## 2. Interface separada da implementação
Interfaces vivem na camada que as consome (`Application/Abstractions/`),
implementações na camada que as realiza (`Infrastructure/...`).
Quem depende, depende da abstração (DIP).

## 3. Classe parcial por método (services e repositórios)
Service/repositório com N métodos = N arquivos parciais, um por método,
mais o arquivo principal com construtor e campos:

```
IUsuarioService.cs                  <- interface, na Application
UsuarioService.cs                   <- partial: construtor + campos
UsuarioService.CriarAsync.cs        <- partial: só o método CriarAsync
UsuarioService.AtualizarAsync.cs
UsuarioService.ExcluirAsync.cs
UsuarioService.ObterPorIdAsync.cs
UsuarioService.ListarAsync.cs
```

No template, veja `OrderRepository.*.cs`, `CachedOrderRepository.*.cs`,
`RedisCacheService.*.cs`, `MassTransitMessageBroker.*.cs` e os handlers
(`CreateOrderHandler.Handle.cs`). Overload com o mesmo nome ganha sufixo
descritivo: `MassTransitMessageBroker.PublishAsyncByType.cs`.

Vale também para: agregado (`Order.Create.cs`, `Order.Cancel.cs`),
endpoints (`OrderEndpoints.MapCreateOrder.cs`), DI por responsabilidade
(`DependencyInjection.AddMessaging.cs`) e middleware.

Não vale para: DTO/record/enum/evento (um arquivo, tipo inteiro),
validator (regras juntas são a leitura dele) e classe de teste
(uma classe por arquivo, testes do mesmo assunto juntos).

## 4. Segregação por responsabilidade nas pastas
Pastas dizem a responsabilidade antes de você abrir o arquivo:

```
Application/Orders/
  Commands/   command, validator e handler de escrita
  Queries/    query e handler de leitura
  Dtos/       contratos de entrada/saída
  Events/     eventos de integração publicados
Infrastructure/
  Persistence/  DbContext, configurations, repositórios EF, UnitOfWork
  Caching/      Redis, decorator de cache, snapshots
  Messaging/    broker, Outbox, consumers
  InternalApi/  client HTTP, token OAuth2
  Options/      uma classe de opções por arquivo
Api/
  Auth/  Endpoints/  Middleware/
```

## 5. SOLID, onde cada princípio aparece no template
- **SRP** — cada classe/arquivo tem um motivo para mudar: handler orquestra,
  domínio decide regra, repositório persiste, decorator cacheia,
  `OutboxDispatcher` publica, `OAuth2TokenProvider` só cuida do token.
- **OCP** — novo broker entra como novo provider/configuração atrás de
  `IMessageBroker`, sem editar handler; novo evento entra com um case no
  mapper, sem tocar no `UnitOfWork`.
- **LSP** — `CachedOrderRepository` e `NullCacheService` substituem as
  implementações reais sem quebrar quem consome: mesmo contrato, mesmo
  comportamento observável.
- **ISP** — interfaces pequenas e focadas (`IOrderRepository`,
  `IUnitOfWork`, `ICacheService`, `IMessageBroker`): ninguém implementa
  método que não usa. Interface crescendo demais é sinal de quebrar.
- **DIP** — Application define as abstrações; Infrastructure implementa;
  Api só compõe. Domain não depende de ninguém.

## 6. Clean Code (o básico que o template já segue)
- Nome diz o que faz: método é verbo (`Cancel`, `PublishAsync`),
  classe é substantivo, boolean é pergunta (`IsInRole`).
- Método curto, um nível de abstração por método; comentário explica
  o **porquê**, nunca repete o **o quê**.
- Sem número mágico solto: TTL, tentativas e timeouts vêm de Options/config.
- Exceção de domínio para regra (`DomainException`), validação na borda
  (FluentValidation), ProblemDetails na Api. Nada de `return null` para erro
  de negócio nem `catch` vazio.
- Segredo fora do código e do appsettings commitado.

## Checklist antes de fechar uma tarefa
- [ ] Criei interface e implementação em arquivos separados?
- [ ] Cada método novo de service/repositório ganhou seu arquivo parcial?
- [ ] Nenhum arquivo novo tem dois tipos dentro?
- [ ] A pasta diz a responsabilidade da classe?
- [ ] Handler continua sem regra de negócio e sem SDK de infraestrutura?
