using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SpecDrivenTemplate.Api.Auth;

namespace SpecDrivenTemplate.Api.Endpoints;

public static partial class DevTokenEndpoint
{
    public static IEndpointRouteBuilder MapDevTokenEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/dev-token", (DevTokenRequest request, IOptions<AuthOptions> options) =>
            {
                var auth = options.Value;
                var claims = new List<Claim>
                {
                    new("sub", request.User),
                    new("name", request.User)
                };
                claims.AddRange(request.Roles.Select(role => new Claim("roles", role)));

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.DevSigningKey));
                var token = new JwtSecurityToken(
                    issuer: AuthOptions.DevIssuer,
                    audience: auth.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(8),
                    signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

                return Results.Ok(new { access_token = new JwtSecurityTokenHandler().WriteToken(token) });
            })
            .AllowAnonymous()
            .WithTags("Dev")
            .WithSummary("DEV ONLY: emite token com os perfis informados");

        return app;
    }
}
