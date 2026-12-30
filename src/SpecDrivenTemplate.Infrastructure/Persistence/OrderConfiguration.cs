using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Infrastructure.Persistence;

/// <summary>Mapeamento do agregado Order — uma configuração por agregado (SRP).</summary>
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.CustomerId).IsRequired();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.DiscountPercentage)
            .HasColumnType("numeric(5,2)")
            .HasDefaultValue(0m)
            .ValueGeneratedNever()
            .IsRequired();
        builder.Ignore(o => o.Subtotal);
        builder.Ignore(o => o.Total);
        builder.Ignore(o => o.DomainEvents);
        builder.HasIndex(o => o.CustomerId);

        builder.OwnsMany(o => o.Items, items =>
        {
            items.ToTable("order_items");
            items.WithOwner().HasForeignKey("OrderId");
            items.Property<int>("Id");
            items.HasKey("OrderId", "Id");
            items.Property(i => i.Sku).HasMaxLength(64).IsRequired();
            items.Property(i => i.Quantity).IsRequired();
            items.Property(i => i.UnitPrice).HasColumnType("numeric(18,2)");
        });
    }
}
