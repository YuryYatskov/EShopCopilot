using System.ComponentModel.DataAnnotations;

namespace EShop.Web.Api;

public sealed class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}

public sealed class ShoppingCartDto
{
    public string CartId { get; set; } = string.Empty;
    public List<CartItemDto> Items { get; set; } = [];
    public decimal TotalAmount { get; set; }
    public int TotalQuantity { get; set; }
}

public sealed class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public sealed class AddCartItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public sealed class UpdateCartItemRequest
{
    public int Quantity { get; set; }
}

public sealed class CheckoutRequest
{
    [Required(ErrorMessage = "Вкажіть ім'я.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть email.")]
    [EmailAddress(ErrorMessage = "Вкажіть коректний email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть адресу доставки.")]
    public string ShippingAddress { get; set; } = string.Empty;
}

public sealed class OrderDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = [];
}

public sealed class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
