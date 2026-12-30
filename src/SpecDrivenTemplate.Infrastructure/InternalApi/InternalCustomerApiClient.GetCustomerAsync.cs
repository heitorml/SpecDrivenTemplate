using System.Net;
using System.Net.Http.Json;
using SpecDrivenTemplate.Application.Abstractions;

namespace SpecDrivenTemplate.Infrastructure.InternalApi;

public sealed partial class InternalCustomerApiClient
{
    public async Task<CustomerDto?> GetCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"/customers/{customerId}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CustomerDto>(cancellationToken);
    }
}
