using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class RedisCacheService
{
    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default) =>
        _cache.SetStringAsync(key, JsonSerializer.Serialize(value),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl },
            cancellationToken);
}
