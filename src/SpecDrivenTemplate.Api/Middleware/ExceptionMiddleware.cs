namespace SpecDrivenTemplate.Api.Middleware;

/// <summary>
/// Última linha de defesa da Api: nenhuma exceção atravessa para o cliente
/// com detalhe interno. A resposta é sempre ProblemDetails genérico
/// (status, título, mensagem segura e traceId para correlacionar com o log).
/// Stack trace, tipo da exceção, SQL, connection string e mensagem interna
/// ficam só no log do servidor — nunca no corpo da resposta.
/// </summary>
public sealed partial class ExceptionMiddleware(
    RequestDelegate next,
    ILogger<ExceptionMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionMiddleware> _logger = logger;
}
