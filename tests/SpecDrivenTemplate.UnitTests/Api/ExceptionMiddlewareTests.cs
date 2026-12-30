using System.Text.Json;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using SpecDrivenTemplate.Api.Middleware;
using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.UnitTests.Api;

// REQ-ERR-001: detalhe interno nunca aparece na resposta de erro.
public sealed class ExceptionMiddlewareTests
{
    private static async Task<(int Status, string Body)> InvokeAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var middleware = new ExceptionMiddleware(
            _ => throw exception,
            NullLogger<ExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return (context.Response.StatusCode, body);
    }

    [Fact]
    public async Task UnhandledException_ReturnsGeneric500_WithoutInternalDetail()
    {
        var secret = "Server=prod-db-interno;Password=segredo; SELECT * FROM usuarios";
        var (status, body) = await InvokeAsync(new InvalidOperationException(secret));

        status.Should().Be(StatusCodes.Status500InternalServerError);
        body.Should().NotContain(secret);
        body.Should().NotContain("InvalidOperationException");
        body.Should().NotContain("SELECT");
        body.Should().Contain("traceId");
    }

    [Fact]
    public async Task DomainException_Returns422_WithBusinessMessage()
    {
        var (status, body) = await InvokeAsync(new DomainException("Pedido já cancelado."));

        status.Should().Be(StatusCodes.Status422UnprocessableEntity);
        body.Should().Contain("Pedido já cancelado.");
    }

    [Fact]
    public async Task ValidationException_Returns400_WithFieldErrors()
    {
        var exception = new ValidationException(
            [new ValidationFailure("Items", "Informe pelo menos um item.")]);

        var (status, body) = await InvokeAsync(exception);

        status.Should().Be(StatusCodes.Status400BadRequest);
        body.Should().Contain("Items");
    }

    [Fact]
    public async Task DependencyFailure_Returns503_WithoutNamingDependency()
    {
        var (status, body) = await InvokeAsync(
            new HttpRequestException("Connection refused: api-interna.empresa.local:8443"));

        status.Should().Be(StatusCodes.Status503ServiceUnavailable);
        body.Should().NotContain("api-interna");
        body.Should().NotContain("8443");
    }

    [Fact]
    public async Task Response_IsProblemDetailsJson()
    {
        var (_, body) = await InvokeAsync(new Exception("boom"));

        using var json = JsonDocument.Parse(body);
        json.RootElement.GetProperty("status").GetInt32().Should().Be(500);
        json.RootElement.GetProperty("title").GetString().Should().Be("Erro interno");
    }
}
