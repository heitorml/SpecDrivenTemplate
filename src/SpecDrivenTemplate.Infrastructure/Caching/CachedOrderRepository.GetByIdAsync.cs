using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class CachedOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cached = await _cache.GetAsync<CachedOrderSnapshot>(Key(id), cancellationToken);
        if (cached is not null)
            return cached.ToOrder();

        var order = await _inner.GetByIdAsync(id, cancellationToken);
        if (order is not null)
            await _cache.SetAsync(Key(id), CachedOrderSnapshot.From(order), _ttl, cancellationToken);

        return order;
    }
}
