using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace SpecDrivenTemplate.Api.Auth;

public static partial class AuthSetup
{
    public static IServiceCollection AddOAuth2Authentication(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var auth = configuration.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? new AuthOptions();
        services.Configure<AuthOptions>(configuration.GetSection(AuthOptions.Section));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                if (!string.IsNullOrWhiteSpace(auth.Authority))
                {
                    // Produção: valida assinatura/issuer/audience contra o IdP via OIDC discovery.
                    options.Authority = auth.Authority;
                    options.Audience = auth.Audience;
                    options.RequireHttpsMetadata = auth.RequireHttpsMetadata;
                }
                else
                {
                    // Dev local sem IdP: chave simétrica + endpoint /auth/dev-token.
                    if (!environment.IsDevelopment())
                        throw new InvalidOperationException(
                            "Auth:Authority é obrigatória fora de Development.");

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = AuthOptions.DevIssuer,
                        ValidAudience = auth.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(auth.DevSigningKey)),
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true
                    };
                }
            });

        services.AddProfilePolicies();
        return services;
    }
}
