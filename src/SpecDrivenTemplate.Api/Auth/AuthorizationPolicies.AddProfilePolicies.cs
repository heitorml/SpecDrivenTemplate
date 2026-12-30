namespace SpecDrivenTemplate.Api.Auth;

public static partial class AuthorizationPolicies
{
    public static IServiceCollection AddProfilePolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(Viewer, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => HasAnyRole(ctx.User, Viewer, Operator, Admin)))
            .AddPolicy(Operator, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => HasAnyRole(ctx.User, Operator, Admin)))
            .AddPolicy(Admin, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => HasAnyRole(ctx.User, Admin)));
        return services;
    }
}
