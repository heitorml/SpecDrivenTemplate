using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class RedisCacheService
{
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var json = await _cache.GetStringAsync(key, cancellationToken);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
