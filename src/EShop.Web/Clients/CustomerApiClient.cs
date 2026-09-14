using System.Net.Http.Json;

namespace EShop.Web.Clients;

public sealed class CustomerApiClient(HttpClient httpClient)
{
    private const string Route = "api/customers";

    public async Task<CustomerDto[]> GetAllAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<CustomerDto[]>(Route, cancellationToken) ?? [];

    public Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<CustomerDto>($"{Route}/{id}", cancellationToken);

    public async Task<CustomerDto> CreateAsync(CustomerDto customer, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(Route, customer, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CustomerDto>(cancellationToken: cancellationToken))!;
    }

    public async Task<CustomerDto> UpdateAsync(
        Guid id,
        CustomerDto customer,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"{Route}/{id}", customer, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CustomerDto>(cancellationToken: cancellationToken))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"{Route}/{id}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}

public sealed class CustomerDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
