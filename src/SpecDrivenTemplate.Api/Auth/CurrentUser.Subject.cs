using System.Security.Claims;

namespace SpecDrivenTemplate.Api.Auth;

public sealed partial class CurrentUser
{
    public string? Subject =>
        User?.FindFirstValue("sub") ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);
}
