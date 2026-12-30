namespace SpecDrivenTemplate.Api.Auth;

public sealed class AuthOptions
{
    public const string Section = "Auth";

    /// <summary>Authority OIDC do seu IdP (Entra ID, Keycloak, Auth0...). Vazio = modo dev local.</summary>
    public string Authority { get; set; } = "";
    public string Audience { get; set; } = "spec-driven-template";
    public bool RequireHttpsMetadata { get; set; } = true;

    /// <summary>Só funciona em Development + esta flag. Nunca ligue fora de dev.</summary>
    public bool DevTokensEnabled { get; set; }
    public string DevSigningKey { get; set; } = "dev-only-signing-key-change-me-32chars-minimum";
    public const string DevIssuer = "spec-driven-template-dev";
}
