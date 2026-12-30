using Microsoft.Extensions.Caching.Distributed;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Caching;

/// <summary>ICacheService sobre Redis. Um arquivo parcial por método.</summary>
public sealed partial class RedisCacheService(IDistributedCache cache) : ICacheService
{
    private readonly IDistributedCache _cache = cache;
}
