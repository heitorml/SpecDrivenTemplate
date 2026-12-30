using FluentValidation;
using MediatR;

namespace SpecDrivenTemplate.Application.Common;

/// <summary>Valida todo command/query que tiver validator registrado, antes do handler.</summary>
public sealed partial class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators = validators;
}
