using Microsoft.EntityFrameworkCore;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

public sealed partial class AppDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
    }
}
