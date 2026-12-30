using System.Security.Claims;
using FluentAssertions;
using SpecDrivenTemplate.Api.Auth;

namespace SpecDrivenTemplate.UnitTests.Api;

// REQ-AUTH-001: perfis hierárquicos Admin > Operator > Viewer, claim "roles" do IdP.
public sealed class AuthorizationPoliciesTests
{
    private static ClaimsPrincipal UserWithRole(string role) =>
        new(new ClaimsIdentity([new Claim("roles", role)], "test"));

    [Theory]
    [InlineData("Admin", true, true, true)]
    [InlineData("Operator", false, true, true)]
    [InlineData("Viewer", false, false, true)]
    [InlineData("Guest", false, false, false)]
    public void Hierarchy_IsRespected(string role, bool admin, bool @operator, bool viewer)
    {
        var user = UserWithRole(role);

        AuthorizationPolicies.HasAnyRole(user, "Admin").Should().Be(admin);
        AuthorizationPolicies.HasAnyRole(user, "Operator", "Admin").Should().Be(@operator);
        AuthorizationPolicies.HasAnyRole(user, "Viewer", "Operator", "Admin").Should().Be(viewer);
    }
}
