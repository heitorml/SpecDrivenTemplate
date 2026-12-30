namespace SpecDrivenTemplate.Api.Auth;

public sealed partial class CurrentUser
{
    public bool IsInRole(string role) =>
        User is not null && AuthorizationPolicies.HasAnyRole(User, role);
}
