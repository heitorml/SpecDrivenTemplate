using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class CachedOrderRepository
{
    public void Update(Order order)
    {
        _inner.Update(order);
        // Invalidação imediata é segura mesmo antes do commit: no pior caso, relê do banco.
        _ = _cache.RemoveAsync(Key(order.Id));
    }
}
