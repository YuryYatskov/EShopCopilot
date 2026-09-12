using EShop.ApiService.Models;
using System.ComponentModel.DataAnnotations;

namespace EShop.ApiService.Services;

public sealed class ShoppingCartService
{
    private const int MaxCartCount = 10_000;
    private const int MaxItemQuantity = 100;
    private static readonly TimeSpan CartLifetime = TimeSpan.FromHours(24);
    private readonly Dictionary<string, ShoppingCart> _carts = new(StringComparer.Ordinal);
    private readonly ProductService _productService;
    private readonly OrderService _orderService;
    private readonly Lock _syncRoot = new();

    public ShoppingCartService(ProductService productService, OrderService orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    public ShoppingCart GetOrCreate(string cartId)
    {
        ValidateCartId(cartId);

        lock (_syncRoot)
        {
            PruneExpiredCarts();
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                if (_carts.Count >= MaxCartCount)
                {
                    throw new InvalidOperationException("The cart capacity has been reached.");
                }

                var now = DateTime.UtcNow;
                cart = new ShoppingCart { CartId = cartId, CreatedAt = now, UpdatedAt = now };
                _carts[cartId] = cart;
            }

            return Clone(cart);
        }
    }

    public ShoppingCart? AddItem(string cartId, int productId, int quantity)
    {
        ValidateCartId(cartId);
        ValidateQuantity(quantity);
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        var product = _productService.GetById(productId);
        if (product is null)
        {
            return null;
        }

        lock (_syncRoot)
        {
            var cart = GetOrCreateInternal(cartId);
            var item = cart.Items.FirstOrDefault(item => item.ProductId == productId);
            if (item is null)
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    Quantity = quantity
                });
            }
            else
            {
                if (item.Quantity > MaxItemQuantity - quantity)
                {
                    throw new ArgumentOutOfRangeException(nameof(quantity), $"Maximum quantity is {MaxItemQuantity}.");
                }

                item.Quantity += quantity;
                item.ProductName = product.Name;
                item.ImageUrl = product.ImageUrl;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            return Clone(cart);
        }
    }

    public ShoppingCart? UpdateItem(string cartId, int productId, int quantity)
    {
        ValidateCartId(cartId);
        ValidateQuantity(quantity);
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        lock (_syncRoot)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                return null;
            }

            var item = cart.Items.FirstOrDefault(item => item.ProductId == productId);
            if (item is null)
            {
                return null;
            }

            item.Quantity = quantity;
            cart.UpdatedAt = DateTime.UtcNow;
            return Clone(cart);
        }
    }

    public bool RemoveItem(string cartId, int productId)
    {
        ValidateCartId(cartId);

        lock (_syncRoot)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                return false;
            }

            var removed = cart.Items.RemoveAll(item => item.ProductId == productId) > 0;
            if (removed)
            {
                cart.UpdatedAt = DateTime.UtcNow;
            }

            return removed;
        }
    }

    public CheckoutResult Checkout(string cartId, CheckoutRequest request)
    {
        ValidateCartId(cartId);
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.CustomerName) ||
            request.CustomerName.Length > 200 ||
            string.IsNullOrWhiteSpace(request.Email) ||
            request.Email.Length > 320 ||
            !new EmailAddressAttribute().IsValid(request.Email) ||
            string.IsNullOrWhiteSpace(request.ShippingAddress) ||
            request.ShippingAddress.Length > 500)
        {
            throw new ArgumentException("Customer name, email, and shipping address must be valid.");
        }

        lock (_syncRoot)
        {
            if (!_carts.TryGetValue(cartId, out var cart) || cart.Items.Count == 0)
            {
                return CheckoutResult.Empty;
            }

            var products = cart.Items
                .Select(item => _productService.GetById(item.ProductId))
                .ToList();
            if (products.Any(product => product is null))
            {
                return CheckoutResult.MissingProduct;
            }

            var order = new Order
            {
                CustomerName = request.CustomerName.Trim(),
                Email = request.Email.Trim(),
                ShippingAddress = request.ShippingAddress.Trim(),
                TotalAmount = cart.Items.Sum(item => item.Quantity * item.UnitPrice),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                Items = cart.Items.Select((item, index) => new OrderItem
                {
                    Id = index + 1,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            var createdOrder = _orderService.Create(order);
            _carts.Remove(cartId);
            return new CheckoutResult(createdOrder);
        }
    }

    private ShoppingCart GetOrCreateInternal(string cartId)
    {
        if (!_carts.TryGetValue(cartId, out var cart))
        {
            if (_carts.Count >= MaxCartCount)
            {
                throw new InvalidOperationException("The cart capacity has been reached.");
            }

            var now = DateTime.UtcNow;
            cart = new ShoppingCart { CartId = cartId, CreatedAt = now, UpdatedAt = now };
            _carts[cartId] = cart;
        }

        return cart;
    }

    private static void ValidateCartId(string cartId)
    {
        if (string.IsNullOrWhiteSpace(cartId) || cartId.Length > 100)
        {
            throw new ArgumentException("A valid cart id is required.", nameof(cartId));
        }

    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity is <= 0 or > MaxItemQuantity)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), $"Quantity must be between 1 and {MaxItemQuantity}.");
        }
    }

    private void PruneExpiredCarts()
    {
        var cutoff = DateTime.UtcNow - CartLifetime;
        foreach (var cartId in _carts
            .Where(pair => pair.Value.UpdatedAt < cutoff)
            .Select(pair => pair.Key)
            .ToList())
        {
            _carts.Remove(cartId);
        }
    }

    private static ShoppingCart Clone(ShoppingCart cart) =>
        new()
        {
            CartId = cart.CartId,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
            Items = cart.Items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                ImageUrl = item.ImageUrl,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };
}

public sealed record CheckoutResult(Order? Order, bool HasMissingProduct = false)
{
    public static CheckoutResult Empty { get; } = new((Order?)null);
    public static CheckoutResult MissingProduct { get; } = new((Order?)null, true);
    public bool IsEmpty => Order is null;
}
