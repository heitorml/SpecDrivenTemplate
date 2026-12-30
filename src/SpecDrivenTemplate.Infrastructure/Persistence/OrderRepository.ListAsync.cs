using Microsoft.EntityFrameworkCore;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class OrderRepository
{
    public async Task<IReadOnlyList<Order>> ListAsync(
        int skip, int take, CancellationToken cancellationToken = default) =>
        await _db.Orders.Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Skip(skip).Take(take)
            .ToListAsync(cancellationToken);
}
