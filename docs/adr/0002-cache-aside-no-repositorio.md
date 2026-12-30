# ADR 0002 — Cache Redis como decorator de repositório

## Contexto
Leituras por Id são o caminho quente; espalhar cache pelos handlers
polui a Application e facilita esquecer invalidação.

## Decisão
- `CachedOrderRepository` decora o repositório EF: cache-aside na leitura,
  invalidação na escrita, snapshot serializável (nunca o agregado direto).
- Lista não é cacheada por padrão.
- `Cache:Enabled=false` troca por `NullCacheService` (dev sem Redis).

## Consequências
- Handler não sabe que cache existe; teste de handler não precisa de Redis.
- Consistência eventual dentro do TTL se outra instância escrever direto no
  banco sem passar pelo repositório — escrita sempre pelo serviço dono.
