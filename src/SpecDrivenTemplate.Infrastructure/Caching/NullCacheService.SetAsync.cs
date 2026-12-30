namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class NullCacheService
{
    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
