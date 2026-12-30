using Microsoft.Extensions.Caching.Distributed;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class RedisCacheService
{
    public Task RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        _cache.RemoveAsync(key, cancellationToken);
}
