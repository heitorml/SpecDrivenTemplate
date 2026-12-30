using Microsoft.Extensions.Logging;

namespace SpecDrivenTemplate.Api.Middleware;

public sealed partial class ExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Cliente desconectou: não há para quem responder e não é erro do servidor.
            _logger.LogDebug("Requisição cancelada pelo cliente em {Path}", context.Request.Path);
        }
        catch (Exception ex)
        {
            var problem = MapToProblem(ex);

            // Detalhe completo só aqui, no log. O cliente recebe apenas o ProblemDetails seguro.
            if (problem.Status >= StatusCodes.Status500InternalServerError)
                _logger.LogError(ex,
                    "Erro {Status} em {Method} {Path} (traceId {TraceId})",
                    problem.Status, context.Request.Method, context.Request.Path,
                    context.TraceIdentifier);
            else
                _logger.LogWarning(
                    "Requisição rejeitada {Status} em {Method} {Path} (traceId {TraceId}): {Reason}",
                    problem.Status, context.Request.Method, context.Request.Path,
                    context.TraceIdentifier, problem.Detail);

            await WriteProblem(context, problem);
        }
    }
}
