using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private readonly AppDbContext _db = db;
}
