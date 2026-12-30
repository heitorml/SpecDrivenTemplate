# Instruções para agentes de IA neste repositório

Este projeto é Spec-Driven Development. Antes de escrever código:

1. Leia `openspec/project.md` e a spec viva da capacidade em `openspec/specs/`.
2. Mudança de comportamento começa em `openspec/changes/<nome>/`
   (proposal -> spec delta -> design -> tasks). Sem spec, sem código.
3. Implemente tarefa a tarefa de `tasks.md`; cada requisito tem ID (REQ-...)
   e o teste que o prova cita esse ID em comentário.
4. Respeite as fronteiras: Domain sem dependência; Application só interfaces;
   SDK de broker/Redis/EF só na Infrastructure; endpoint sempre com policy.
5. Evento novo: domínio -> mapeamento em `OutboxEventMapper` -> contrato de
   integração versionado. Nunca publique direto no broker a partir de handler.
6. Não invente requisito: se a spec não diz, pergunte ou proponha no proposal.
7. Ao concluir a change, funda o delta na spec viva e marque as tasks.

## Convenções de código (obrigatórias)
Leia `docs/code-conventions.md` antes de criar arquivo novo. Resumo:
- Um tipo por arquivo; interface nunca no mesmo arquivo da implementação.
- Service/repositório/handler: classe `partial`, um arquivo por método
  (`UsuarioService.CriarAsync.cs`, `OrderRepository.GetByIdAsync.cs`).
  Arquivo principal só com construtor e campos.
- Segregue por responsabilidade nas pastas (Commands/Queries/Dtos/Events,
  Persistence/Caching/Messaging/InternalApi, Auth/Endpoints/Middleware).
- SOLID na prática: regra no Domain, handler orquestra, interface pequena
  na Application, implementação na Infrastructure.
- Erro para o cliente é sempre ProblemDetails genérico via
  `ExceptionMiddleware` (REQ-ERR-001): nunca exponha mensagem de exceção,
  stack, SQL ou host interno na resposta. Só validação (400) e regra de
  domínio (422) têm mensagem própria; detalhe completo vai para o log,
  correlacionado pelo traceId.
