using System.Security.Claims;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Api.Endpoints;

namespace SpecDrivenTemplate.UnitTests.Api;

// REQ-AUTH-001, REQ-ORD-007: perfis hierárquicos Admin > Operator > Viewer, claim "roles" do IdP.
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

    [Theory] // REQ-ORD-007, REQ-AUTH-001: policy Operator permite Operator e Admin e bloqueia Viewer e não autenticado
    [InlineData("Admin", true)]
    [InlineData("Operator", true)]
    [InlineData("Viewer", false)]
    [InlineData(null, false)]
    public async Task OperatorPolicy_ForApplyDiscount_AuthorizesOnlyOperatorAndAdmin(string? role, bool expectedAuthorized)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddProfilePolicies();
        await using var provider = services.BuildServiceProvider();
        var authService = provider.GetRequiredService<IAuthorizationService>();
        var user = role is null ? new ClaimsPrincipal(new ClaimsIdentity()) : UserWithRole(role);

        var result = await authService.AuthorizeAsync(user, resource: null, AuthorizationPolicies.Operator);

        result.Succeeded.Should().Be(expectedAuthorized);
    }

    [Fact] // REQ-ORD-007: POST /orders/{id:guid}/discount declara policy Operator
    public async Task ApplyDiscountEndpoint_IsMappedWithOperatorPolicy()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddSingleton(Mock.Of<IMediator>());
        await using var app = builder.Build();
        app.MapOrderEndpoints();

        var endpoint = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(ds => ds.Endpoints)
            .OfType<RouteEndpoint>()
            .FirstOrDefault(e =>
                string.Equals(e.RoutePattern.RawText, "/orders/{id:guid}/discount", StringComparison.OrdinalIgnoreCase) &&
                (e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods.Contains("POST") ?? false));

        endpoint.Should().NotBeNull();
        endpoint!.Metadata.GetOrderedMetadata<IAuthorizeData>()
            .Should().Contain(a => a.Policy == AuthorizationPolicies.Operator);
    }
}
