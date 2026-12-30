using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class OrderRepository
{
    public void Update(Order order) => _db.Orders.Update(order);
}
