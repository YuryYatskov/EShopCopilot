using System.Net;
using System.Net.Http.Json;

namespace EShop.Web.Api;

public sealed class ShopApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<ProductDto>>("api/products", cancellationToken) ?? [];

    public Task<ShoppingCartDto?> GetCartAsync(string cartId, CancellationToken cancellationToken = default) =>
        httpClient.GetFromJsonAsync<ShoppingCartDto>($"api/carts/{Uri.EscapeDataString(cartId)}", cancellationToken);

    public async Task<ShoppingCartDto> AddToCartAsync(
        string cartId,
        int productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            $"api/carts/{Uri.EscapeDataString(cartId)}/items",
            new AddCartItemRequest { ProductId = productId, Quantity = quantity },
            cancellationToken);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<ShoppingCartDto>(cancellationToken: cancellationToken))!;
    }

    public async Task<ShoppingCartDto> UpdateCartItemAsync(
        string cartId,
        int productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"api/carts/{Uri.EscapeDataString(cartId)}/items/{productId}",
            new UpdateCartItemRequest { Quantity = quantity },
            cancellationToken);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<ShoppingCartDto>(cancellationToken: cancellationToken))!;
    }

    public async Task RemoveFromCartAsync(string cartId, int productId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/carts/{Uri.EscapeDataString(cartId)}/items/{productId}",
            cancellationToken);
        await EnsureSuccessAsync(response);
    }

    public async Task<OrderDto> CheckoutAsync(
        string cartId,
        CheckoutRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            $"api/carts/{Uri.EscapeDataString(cartId)}/checkout",
            request,
            cancellationToken);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<OrderDto>(cancellationToken: cancellationToken))!;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var detail = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(detail) ? response.ReasonPhrase : detail,
            null,
            response.StatusCode);
    }
}
