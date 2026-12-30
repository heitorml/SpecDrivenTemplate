using System.Security.Claims;

namespace SpecDrivenTemplate.Api.Auth;

public sealed partial class CurrentUser
{
    public IReadOnlyCollection<string> Roles =>
        User?.Claims
            .Where(c => c.Type is "roles" or "role" or ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList() ?? [];
}
