namespace SpecDrivenTemplate.Domain.Common;

/// <summary>Violação de regra de negócio. A Api traduz para 422 ProblemDetails.</summary>
public sealed class DomainException(string message) : Exception(message);
