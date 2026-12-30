using FluentAssertions;
using Moq;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Domain.Orders;
using SpecDrivenTemplate.Infrastructure.Caching;

namespace SpecDrivenTemplate.UnitTests.Infrastructure;

// REQ-CACHE-001/002: cache-aside na leitura, invalidação na escrita.
public sealed class CachedOrderRepositoryTests
{
    private readonly Mock<IOrderRepository> _inner = new();
    private readonly Mock<ICacheService> _cache = new();

    private CachedOrderRepository Sut() =>
        new(_inner.Object, _cache.Object, TimeSpan.FromMinutes(5));

    [Fact]
    public async Task GetById_CacheHit_DoesNotHitDatabase()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 10m)]);
        _cache.Setup(c => c.GetAsync<CachedOrderSnapshot>(
                $"orders:{order.Id}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CachedOrderSnapshot.From(order));

        var result = await Sut().GetByIdAsync(order.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(order.Id);
        result.Total.Should().Be(10m);
        _inner.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetById_CacheMiss_ReadsDatabaseAndPopulatesCache()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 10m)]);
        _cache.Setup(c => c.GetAsync<CachedOrderSnapshot>(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CachedOrderSnapshot?)null);
        _inner.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await Sut().GetByIdAsync(order.Id);

        result!.Id.Should().Be(order.Id);
        _cache.Verify(c => c.SetAsync($"orders:{order.Id}",
            It.IsAny<CachedOrderSnapshot>(),
            TimeSpan.FromMinutes(5), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Update_InvalidatesCache()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 1, 10m)]);

        Sut().Update(order);

        _inner.Verify(r => r.Update(order), Times.Once);
        _cache.Verify(c => c.RemoveAsync($"orders:{order.Id}", It.IsAny<CancellationToken>()), Times.Once);
    }
}
