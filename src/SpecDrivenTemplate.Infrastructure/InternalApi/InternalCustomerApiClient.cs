using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.InternalApi;

public sealed partial class InternalCustomerApiClient(HttpClient httpClient)
    : IInternalCustomerApiClient
{
    private readonly HttpClient _httpClient = httpClient;
}
