using System.Security.Claims;

namespace SpecDrivenTemplate.Api.Auth;

public static partial class AuthorizationPolicies
{
    /// <summary>
    /// Aceita a claim de perfil nos formatos comuns de IdP:
    /// "roles" (Entra ID), "role" e ClaimTypes.Role.
    /// Keycloak coloca em realm_access.roles — mapeie na borda (claim action) se for o seu caso.
    /// </summary>
    public static bool HasAnyRole(ClaimsPrincipal user, params string[] roles) =>
        user.Claims
            .Where(c => c.Type is "roles" or "role" or ClaimTypes.Role)
            .Any(c => roles.Contains(c.Value, StringComparer.OrdinalIgnoreCase));
}
