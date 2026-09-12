using EShop.Web.Api;
using Microsoft.JSInterop;

namespace EShop.Web.Services;

public sealed class CartState(ShopApiClient apiClient, IJSRuntime jsRuntime)
{
    private const string StorageKey = "eshop-cart-id";
    private bool _initialized;

    public ShoppingCartDto Cart { get; private set; } = new();
    public bool IsInitialized => _initialized;
    public event Action? Changed;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized)
        {
            return;
        }

        var cartId = await jsRuntime.InvokeAsync<string?>("cartStorage.get", cancellationToken, StorageKey);
        if (string.IsNullOrWhiteSpace(cartId))
        {
            cartId = Guid.NewGuid().ToString("N");
            await jsRuntime.InvokeVoidAsync("cartStorage.set", cancellationToken, StorageKey, cartId);
        }

        Cart = await apiClient.GetCartAsync(cartId, cancellationToken) ?? new ShoppingCartDto { CartId = cartId };
        _initialized = true;
        Changed?.Invoke();
    }

    public async Task AddAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        Cart = await apiClient.AddToCartAsync(Cart.CartId, productId, quantity, cancellationToken);
        Changed?.Invoke();
    }

    public async Task UpdateAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        Cart = await apiClient.UpdateCartItemAsync(Cart.CartId, productId, quantity, cancellationToken);
        Changed?.Invoke();
    }

    public async Task RemoveAsync(int productId, CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        await apiClient.RemoveFromCartAsync(Cart.CartId, productId, cancellationToken);
        Cart = await apiClient.GetCartAsync(Cart.CartId, cancellationToken) ?? new ShoppingCartDto { CartId = Cart.CartId };
        Changed?.Invoke();
    }

    public void Clear()
    {
        Cart = new ShoppingCartDto { CartId = Cart.CartId };
        Changed?.Invoke();
    }

    private void EnsureInitialized()
    {
        if (!_initialized)
        {
            throw new InvalidOperationException("The cart state has not been initialized.");
        }
    }
}
