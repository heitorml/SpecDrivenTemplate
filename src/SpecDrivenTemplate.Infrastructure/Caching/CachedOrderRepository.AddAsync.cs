using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed partial class CachedOrderRepository
{
    public Task AddAsync(Order order, CancellationToken cancellationToken = default) =>
        // Não cacheia aqui: ainda não houve commit do UnitOfWork.
        _inner.AddAsync(order, cancellationToken);
}
