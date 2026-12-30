using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Options;
using SpecDrivenTemplate.Infrastructure;
using SpecDrivenTemplate.Infrastructure.InternalApi;

namespace SpecDrivenTemplate.UnitTests.Infrastructure;

// REQ-INT-001: token client-credentials é obtido uma vez e reutilizado até perto de expirar.
public sealed class OAuth2TokenProviderTests
{
    [Fact]
    public async Task GetAccessToken_CachesUntilExpiry()
    {
        var calls = 0;
        var handler = new StubHttpMessageHandler(() =>
        {
            calls++;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"access_token":"token-abc","expires_in":3600}""",
                    Encoding.UTF8, "application/json")
            };
        });

        var provider = new OAuth2TokenProvider(
            new StubHttpClientFactory(handler),
            Options.Create(new InternalApiOptions
            {
                TokenUrl = "https://login.exemplo.local/oauth2/token",
                ClientId = "client",
                ClientSecret = "secret",
                Scope = "api.read"
            }));

        var first = await provider.GetAccessTokenAsync();
        var second = await provider.GetAccessTokenAsync();

        first.Should().Be("token-abc");
        second.Should().Be("token-abc");
        calls.Should().Be(1);
    }

}
