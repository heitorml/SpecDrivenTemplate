namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class NullCacheService
{
    public Task RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
