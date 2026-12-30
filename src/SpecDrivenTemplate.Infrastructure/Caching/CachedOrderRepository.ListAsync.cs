using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class CachedOrderRepository
{
    public Task<IReadOnlyList<Order>> ListAsync(
        int skip, int take, CancellationToken cancellationToken = default) =>
        _inner.ListAsync(skip, take, cancellationToken);
}
