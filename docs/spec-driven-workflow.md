# Spec-Driven Development neste template

A ideia: a especificação é a fonte da verdade, o código é consequência.
Isso vale para você, para o time e para o agente de IA que for mexer aqui —
em vez de prompt solto ("cria um endpoint de cancelamento"), o agente lê a
spec, propõe o delta, e só então implementa contra requisitos verificáveis.

## O ciclo

### 1. Proposal (`openspec/changes/<nome>/proposal.md`)
Por quê, o quê, fora de escopo, impacto. Curto. Se não cabe em uma página,
a change provavelmente é grande demais — quebre.

### 2. Spec delta (`.../specs/<capacidade>/spec.md`)
Requisitos com ID estável (`REQ-ORD-004`), linguagem SHALL e cenários
Given/When/Then, incluindo erro e permissão. Requisito bom é observável:
dá para testar sem conhecer a implementação.

### 3. Design (`design.md`)
Só quando há decisão real: onde mora cada peça, trade-off, risco
(idempotência, cache, ordenação). Decisão estrutural que vai durar vira
ADR em `docs/adr/`.

### 4. Tasks (`tasks.md`)
Passos pequenos na ordem Domain -> Application -> Infrastructure -> Api,
cada um com o teste que o valida. É o roteiro que o agente executa —
e o que você revisa.

### 5. Implementação
Teste citando o REQ no comentário. Verde antes de avançar.
Se durante a implementação a spec se mostrar errada, corrija a spec
primeiro — não deixe código e spec divergirem "para arrumar depois".

### 6. Fechamento
Funda o delta na spec viva (`openspec/specs/<capacidade>/spec.md`),
marque as tasks e arquive a change. A spec viva é o que o próximo
humano/agente lê para entender o sistema como ele é hoje.

## Exemplo completo no template
`openspec/changes/add-order-cancellation/` mostra proposal + tasks de uma
change já implementada, e o resultado fundido está em
`openspec/specs/orders/spec.md` (REQ-ORD-004), com testes nomeados.

## Erros comuns
- Spec que descreve implementação ("usar Redis com TTL de 300s" como
  requisito de negócio) em vez de comportamento.
- Requisito sem cenário de erro e sem perfil autorizado.
- Implementar primeiro e "documentar depois" — a spec vira ficção.
- Change gigante: prefira várias pequenas, cada uma entregável.
