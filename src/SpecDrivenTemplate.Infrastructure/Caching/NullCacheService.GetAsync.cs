namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class NullCacheService
{
    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) =>
        Task.FromResult<T?>(default);
}
