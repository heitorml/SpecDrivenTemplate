using System.Security.Claims;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Api.Auth;

/// <summary>ICurrentUser sobre o HttpContext. Uma responsabilidade por arquivo parcial.</summary>
public sealed partial class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor = accessor;

    private ClaimsPrincipal? User => _accessor.HttpContext?.User;
}
