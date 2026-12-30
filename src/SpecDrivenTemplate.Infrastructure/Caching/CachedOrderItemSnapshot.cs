namespace SpecDrivenTemplate.Infrastructure.Caching;

public sealed record CachedOrderItemSnapshot(string Sku, int Quantity, decimal UnitPrice);
