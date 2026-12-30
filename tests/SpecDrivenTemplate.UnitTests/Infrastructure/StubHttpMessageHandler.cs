namespace SpecDrivenTemplate.UnitTests.Infrastructure;

/// <summary>Handler HTTP fake para testes de client/token.</summary>
public sealed class StubHttpMessageHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(respond());
}
