using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Caching;

/// <summary>
/// Decorator: cache-aside no Redis sobre o repositório EF.
/// Leitura por Id vem do cache; escrita invalida. Lista não é cacheada
/// (invalidação de lista custa mais do que economiza — cacheie se medir necessidade).
/// Um arquivo parcial por método da interface.
/// </summary>
public sealed partial class CachedOrderRepository(
    IOrderRepository inner,
    ICacheService cache,
    TimeSpan ttl) : IOrderRepository
{
    private readonly IOrderRepository _inner = inner;
    private readonly ICacheService _cache = cache;
    private readonly TimeSpan _ttl = ttl;

    private static string Key(Guid id) => $"orders:{id}";
}
