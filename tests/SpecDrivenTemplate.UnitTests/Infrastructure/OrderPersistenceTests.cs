using System.Text;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Update;
using SpecDrivenTemplate.Domain.Orders;
using SpecDrivenTemplate.Infrastructure.Persistence;

namespace SpecDrivenTemplate.UnitTests.Infrastructure;

public sealed class OrderPersistenceTests
{
    private const string DummyConnectionString =
        "Host=localhost;Port=5432;Database=specdriven;Username=postgres;Password=postgres";

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(DummyConnectionString)
            .Options;

        return new AppDbContext(options);
    }

    [Fact] // REQ-ORD-005: DiscountPercentage é mapeada como numeric(5,2) NOT NULL com DEFAULT 0 e ValueGeneratedNever
    public void OrderConfiguration_MapsDiscountPercentageAsNotNullWithDefaultZeroAndExplicitWrites()
    {
        using var db = CreateDbContext();

        var entityType = db.Model.FindEntityType(typeof(Order));
        entityType.Should().NotBeNull();

        var property = entityType!.FindProperty(nameof(Order.DiscountPercentage));
        property.Should().NotBeNull();
        property!.IsNullable.Should().BeFalse();
        property.GetColumnType().Should().Be("numeric(5,2)");
        property.GetDefaultValue().Should().Be(0m);
        property.ValueGenerated.Should().Be(ValueGenerated.Never);
    }

    [Fact] // REQ-ORD-005: migrations versionam schema e adicionam DiscountPercentage NOT NULL DEFAULT 0 com backfill
    public void Migrations_ConfigureDiscountPercentageNotNullDefaultZeroWithBackfill_AndMatchModel()
    {
        using var db = CreateDbContext();

        var migrations = db.Database.GetMigrations().ToList();
        migrations.Should().Contain(m => m.EndsWith("_Initial", StringComparison.Ordinal));
        migrations.Should().Contain(m => m.EndsWith("_AddOrderDiscountPercentage", StringComparison.Ordinal));
        db.Database.HasPendingModelChanges().Should().BeFalse();

        var createScript = db.Database.GenerateCreateScript();
        createScript.Should().MatchRegex(
            @"""DiscountPercentage""\s+numeric\(5,2\)\s+NOT NULL\s+DEFAULT\s+0(\.0+)?");

        var migrationScript = db.GetService<IMigrator>().GenerateScript();
        migrationScript.Should().MatchRegex(
            @"ALTER TABLE orders ADD ""DiscountPercentage"" numeric\(5,2\) NOT NULL DEFAULT 0(\.0+)?;");
        migrationScript.Should().Contain(
            """UPDATE orders SET "DiscountPercentage" = 0 WHERE "DiscountPercentage" IS NULL;""");
    }

    [Fact] // REQ-ORD-005: INSERT de pedido recém-criado sem desconto envia DiscountPercentage = 0 explicitamente (sem omitir nem enviar NULL)
    public void InsertOrder_WithoutDiscount_ExplicitlyWritesZeroDiscountPercentage()
    {
        using var db = CreateDbContext();
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 2, 10m)]);
        order.DiscountPercentage.Should().Be(0m);
        order.Total.Should().Be(order.Subtotal);

        db.Orders.Add(order);
        db.ChangeTracker.DetectChanges();

#pragma warning disable EF1001 // Uso intencional de serviços internos do EF Core para inspecionar o INSERT gerado sem banco ativo.
        var stateManager = db.GetService<IStateManager>();
        var updateAdapter = db.GetService<IUpdateAdapterFactory>().Create();
        var batchPreparer = db.GetService<ICommandBatchPreparer>();
        var sqlGenerator = db.GetService<IUpdateSqlGenerator>();

        var batches = batchPreparer
            .BatchCommands(stateManager.GetEntriesToSave(cascadeChanges: true), updateAdapter)
            .ToList();
#pragma warning restore EF1001

        var orderInsert = batches
            .SelectMany(b => b.ModificationCommands)
            .Should()
            .ContainSingle(c => c.TableName == "orders" && c.EntityState == EntityState.Added)
            .Subject;

        var discountColumn = orderInsert.ColumnModifications
            .Should()
            .ContainSingle(c => c.ColumnName == "DiscountPercentage")
            .Subject;

        discountColumn.IsWrite.Should().BeTrue();
        discountColumn.Value.Should().Be(0m);

        var sql = new StringBuilder();
        sqlGenerator.AppendInsertOperation(sql, orderInsert, commandPosition: 0);
        sql.ToString().Should().Contain("INSERT INTO orders");
        sql.ToString().Should().Contain("\"DiscountPercentage\"");
    }
}
