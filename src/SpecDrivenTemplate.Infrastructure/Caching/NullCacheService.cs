using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Caching;

/// <summary>Cache desligado (Cache:Enabled=false) — dev sem Redis, testes, etc.</summary>
public sealed partial class NullCacheService : ICacheService;
