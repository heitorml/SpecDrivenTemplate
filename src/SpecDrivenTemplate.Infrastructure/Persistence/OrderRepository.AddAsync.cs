using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class OrderRepository
{
    public async Task AddAsync(Order order, CancellationToken cancellationToken = default) =>
        await _db.Orders.AddAsync(order, cancellationToken);
}
