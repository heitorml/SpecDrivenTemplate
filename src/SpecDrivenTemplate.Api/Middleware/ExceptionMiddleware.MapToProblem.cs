using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Polly.CircuitBreaker;
using Polly.Timeout;
using SpecDrivenTemplate.Domain.Common;

namespace SpecDrivenTemplate.Api.Middleware;

public sealed partial class ExceptionMiddleware
{
    /// <summary>
    /// Traduz exceção para resposta segura. Só duas mensagens atravessam:
    /// erro de validação (o cliente precisa corrigir o campo) e regra de
    /// domínio (mensagem de negócio escrita para ser lida). Todo o resto
    /// vira texto genérico — a mensagem original pode conter SQL, nome de
    /// tabela, host interno, caminho de arquivo ou dado sensível.
    /// </summary>
    private static Problem MapToProblem(Exception exception) => exception switch
    {
        ValidationException ex => new Problem(
            StatusCodes.Status400BadRequest,
            "Validação falhou",
            string.Join("; ", ex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"))),

        DomainException ex => new Problem(
            StatusCodes.Status422UnprocessableEntity,
            "Regra de negócio",
            ex.Message),

        DbUpdateConcurrencyException => new Problem(
            StatusCodes.Status409Conflict,
            "Conflito de concorrência",
            "O registro foi alterado por outra operação. Recarregue e tente novamente."),

        // Dependência fora do ar / circuit breaker aberto / timeout:
        // o cliente sabe que é transitório, sem saber qual dependência é.
        BrokenCircuitException or TimeoutRejectedException or HttpRequestException => new Problem(
            StatusCodes.Status503ServiceUnavailable,
            "Serviço temporariamente indisponível",
            "Uma dependência necessária está indisponível no momento. Tente novamente em instantes."),

        TimeoutException or TaskCanceledException => new Problem(
            StatusCodes.Status504GatewayTimeout,
            "Tempo esgotado",
            "A operação demorou mais que o esperado. Tente novamente."),

        _ => new Problem(
            StatusCodes.Status500InternalServerError,
            "Erro interno",
            "Ocorreu um erro inesperado. Informe o traceId ao suporte.")
    };

    private sealed record Problem(int Status, string Title, string Detail);
}
