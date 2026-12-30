# SDD + OpenSpec no Claude Code e no Antigravity — passo a passo

O fluxo é o mesmo nas duas ferramentas; muda só onde você digita.
A spec mora no repositório (`openspec/`), então dá para propor numa
ferramenta e aplicar na outra sem perder nada.

## Preparação (uma vez por máquina)

Pré-requisito: Node.js 22.20 ou mais novo.

```bash
node --version
npm install -g @fission-ai/openspec@latest
openspec --version
```

> OpenSpec 2.x usa skills: `/openspec-propose`, `/openspec-apply-change`,
> `/openspec-archive-change`. Tutoriais antigos mostram `/opsx:propose`
> (1.x) ou `/openspec:proposal` (ainda mais antigo) — se o comando não
> aparecer, confira a versão antes de tudo.

## Preparação (uma vez por projeto)

```bash
# 1. Gere o projeto a partir do template (ou descompacte o zip)
dotnet new install ./SpecDrivenTemplate
dotnet new sdd-clean -n MeuSistema -o MeuSistema
cd MeuSistema

# 2. Versionamento ANTES de qualquer agente mexer
git init
git add .
git commit -m "chore: template SDD inicial"

# 3. Instale as skills do OpenSpec para as duas ferramentas
openspec init --scope project --tools claude,antigravity

# 4. Confira o que foi criado e commite
git status
git add .
git commit -m "chore: skills do OpenSpec (Claude + Antigravity)"
```

O `init` cria `openspec/config.yaml` e as skills em `.agents/skills/`
(compartilhadas pelas duas ferramentas). As specs e changes que já vieram
no template (`openspec/specs/`, `openspec/changes/`) são preservadas —
confira o `git diff` mesmo assim.

As regras do projeto já estão onde cada ferramenta lê:
- **Claude Code** lê `CLAUDE.md`, que importa o `AGENTS.md`.
- **Antigravity** lê `AGENTS.md` (regra sempre ativa) e as skills em
  `.agents/skills/`.

## O ciclo de uma feature (igual nas duas)

### 1. Explore (opcional, recomendado em mudança grande)
```
/openspec-explore Quero permitir desconto percentual no pedido.
Quais regras e impactos você enxerga no domínio atual?
```
Modo de pensamento: o agente lê o código e pesa opções, sem escrever nada.

### 2. Propose — a spec nasce antes do código
```
/openspec-propose adicionar desconto percentual ao pedido, aplicado
antes do cálculo do total, somente perfil Operator ou Admin, desconto
entre 0% e 30%, evento OrderDiscountApplied publicado via Outbox
```
Isso cria `openspec/changes/<nome>/` com `proposal.md`, delta de spec,
`design.md` e `tasks.md`.

### 3. Revise a spec (a etapa que mais importa)
Abra os arquivos gerados e corrija **antes** de implementar:
- O requisito está observável (Given/When/Then), com cenário de erro?
- Diz quem pode fazer (perfil) e qual evento publica?
- `tasks.md` está em passos pequenos, cada um com o teste que o prova?
- Algo foi inventado que você não pediu? Apague da spec agora.

Se precisar ajustar depois: `/openspec-update-change`.

### 4. Apply — implemente a partir da spec
Abra uma **sessão nova** (contexto limpo, só a spec manda) e rode:
```
/openspec-apply-change
```
O agente executa `tasks.md` item a item, marcando o que concluiu.
Acompanhe o diff: regra no Domain, handler orquestrando, partial por
método, teste citando o ID do requisito.

### 5. Verifique você mesmo
```bash
dotnet test
git diff
```
Teste verde e diff coerente com a spec = pode fechar. Se o código divergiu
da spec, corrija a spec primeiro ou mande o agente corrigir o código —
nunca deixe os dois divergirem "para arrumar depois".

### 6. Archive — a spec viva absorve a mudança
```
/openspec-archive-change
```
O delta é fundido em `openspec/specs/<capacidade>/spec.md` e a change vai
para `openspec/changes/archive/` com a data. Commite tudo junto:
spec + código + testes no mesmo commit/PR.

## Particularidades de cada ferramenta

### Claude Code
- Rode `claude` na raiz do projeto; os comandos `/openspec-*` aparecem
  no autocomplete depois do `init` (reinicie a sessão se não aparecerem).
- Sessão nova entre propose e apply: quem implementa lê a spec, não a
  conversa que a gerou — é isso que prova que a spec está completa.

### Antigravity
- Abra a pasta do projeto; o `AGENTS.md` entra como regra sempre ativa e
  as skills do OpenSpec aparecem pelo nome (`/openspec-propose` etc.).
- Use o modo de planejamento do agente na etapa de propose e revise o
  artefato/plano antes de autorizar a execução — é o equivalente ao
  "revise a spec" do passo 3.
- Confira o diff arquivo a arquivo antes de aceitar, principalmente em
  `openspec/` (spec alterada sem você pedir é sinal de alerta).

## Erros comuns
- Pedir a feature direto no chat sem propose: vira prompt solto, sem spec.
- Aceitar a spec gerada sem ler: o agente inventa requisito com confiança.
- Change gigante: quebre em changes pequenas, cada uma entregável.
- Implementar primeiro e "documentar depois": a spec vira ficção.
- Misturar duas features na mesma change: archive e revisão viram bagunça.
