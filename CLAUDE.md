@AGENTS.md

# Claude Code neste projeto

As instruções completas estão em `AGENTS.md` (importado acima). Resumo do fluxo:

1. **Sem spec, sem código.** Toda mudança de comportamento começa como change em
   `openspec/changes/<nome>/` (proposal -> spec delta -> design -> tasks).
2. Antes de implementar, leia `openspec/project.md` e a spec viva da capacidade
   em `openspec/specs/`.
3. Implemente tarefa a tarefa de `tasks.md`; cada teste cita o ID do requisito
   (REQ-...) em comentário.
4. Ao terminar, rode `dotnet test` e só então marque as tasks como concluídas e
   funda o delta na spec viva.
5. Não invente requisito: se a spec não diz, pergunte ou proponha no proposal.
6. Código segue `docs/code-conventions.md`: um tipo por arquivo, interface
   separada da implementação e classe parcial por método em services e
   repositórios (`OrderRepository.GetByIdAsync.cs`).
