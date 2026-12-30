namespace SpecDrivenTemplate.Infrastructure;

public sealed class CacheOptions
{
    public const string Section = "Cache";
    public bool Enabled { get; set; } = true;
    public int OrderTtlSeconds { get; set; } = 300;
}
