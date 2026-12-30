namespace SpecDrivenTemplate.Infrastructure;

public sealed class InternalApiOptions
{
    public const string Section = "InternalApi";
    public string BaseUrl { get; set; } = "http://localhost:5999";
    public string TokenUrl { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string Scope { get; set; } = "";
}
