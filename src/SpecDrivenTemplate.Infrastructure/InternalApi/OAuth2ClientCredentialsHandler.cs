namespace SpecDrivenTemplate.Infrastructure.InternalApi;

/// <summary>Injeta o Bearer token em cada chamada à API interna.</summary>
public sealed partial class OAuth2ClientCredentialsHandler(OAuth2TokenProvider tokenProvider)
    : DelegatingHandler
{
    private readonly OAuth2TokenProvider _tokenProvider = tokenProvider;
}
