namespace SpecDrivenTemplate.Api.Middleware;

public sealed partial class ExceptionMiddleware
{
    private static async Task WriteProblem(HttpContext context, Problem problem)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = problem.Status;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = $"https://httpstatuses.io/{problem.Status}",
            title = problem.Title,
            status = problem.Status,
            detail = problem.Detail,
            // traceId é a ponte segura: cliente informa, suporte acha o log completo.
            traceId = context.TraceIdentifier
        });
    }
}
