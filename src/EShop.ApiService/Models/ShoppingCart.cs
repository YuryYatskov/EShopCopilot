namespace EShop.ApiService.Models;

public class ShoppingCart
{
    public string CartId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<CartItem> Items { get; set; } = [];
    public decimal TotalAmount => Items.Sum(item => item.UnitPrice * item.Quantity);
    public int TotalQuantity => Items.Sum(item => item.Quantity);
}
