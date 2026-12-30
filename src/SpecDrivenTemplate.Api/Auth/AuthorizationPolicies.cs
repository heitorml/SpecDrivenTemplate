namespace SpecDrivenTemplate.Api.Auth;

/// <summary>
/// Perfis do template. Hierarquia: Admin > Operator > Viewer.
/// Endpoint declara a policy mínima; quem tem perfil acima também passa.
/// </summary>
public static partial class AuthorizationPolicies
{
    public const string Viewer = "Viewer";
    public const string Operator = "Operator";
    public const string Admin = "Admin";
}
