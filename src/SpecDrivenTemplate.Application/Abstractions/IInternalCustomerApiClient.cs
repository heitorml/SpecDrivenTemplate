namespace SpecDrivenTemplate.Application.Abstractions;

/// <summary>
/// Exemplo de chamada a API interna protegida por OAuth2 (client credentials).
/// Token, retry e circuit breaker ficam na Infrastructure; aqui só o contrato.
/// </summary>
public interface IInternalCustomerApiClient
{
    Task<CustomerDto?> GetCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
}
