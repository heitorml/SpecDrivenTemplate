using Microsoft.EntityFrameworkCore;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class OrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
}
