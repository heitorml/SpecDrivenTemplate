using Microsoft.Extensions.Options;

namespace SpecDrivenTemplate.Infrastructure.InternalApi;

/// <summary>
/// Obtém e cacheia o access token (client credentials) da API interna.
/// Renova 30s antes de expirar; um único refresh por vez (semaphore).
/// ClientSecret vem de user-secrets / variável de ambiente — nunca do appsettings commitado.
/// </summary>
public sealed partial class OAuth2TokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<InternalApiOptions> options)
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly IOptions<InternalApiOptions> _options = options;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private string? _accessToken;
    private DateTimeOffset _expiresAt = DateTimeOffset.MinValue;
}
