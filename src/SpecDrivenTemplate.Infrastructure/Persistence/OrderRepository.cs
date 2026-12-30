using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

/// <summary>
/// Implementação EF de IOrderRepository. Um arquivo parcial por método:
/// OrderRepository.GetByIdAsync.cs, OrderRepository.ListAsync.cs, etc.
/// </summary>
public sealed partial class OrderRepository(AppDbContext db) : IOrderRepository
{
    private readonly AppDbContext _db = db;
}
