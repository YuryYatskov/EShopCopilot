using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public sealed class OrderService
{
    private readonly List<Order> _orders =
    [
        new()
        {
            Id = 1,
            CustomerName = "Alex Johnson",
            TotalAmount = 219.49m,
            Status = "Processing",
            CreatedAt = new DateTime(2026, 1, 15),
            Items =
            [
                new()
                {
                    Id = 1,
                    ProductId = 1,
                    ProductName = "Aurora Wireless Headphones",
                    Quantity = 1,
                    UnitPrice = 129.99m
                },
                new()
                {
                    Id = 2,
                    ProductId = 2,
                    ProductName = "Nimbus Mechanical Keyboard",
                    Quantity = 1,
                    UnitPrice = 89.50m
                }
            ]
        },
        new()
        {
            Id = 2,
            CustomerName = "Morgan Lee",
            TotalAmount = 89.50m,
            Status = "Shipped",
            CreatedAt = new DateTime(2026, 1, 16),
            Items =
            [
                new()
                {
                    Id = 1,
                    ProductId = 2,
                    ProductName = "Nimbus Mechanical Keyboard",
                    Quantity = 1,
                    UnitPrice = 89.50m
                }
            ]
        }
    ];

    private readonly Lock _syncRoot = new();

    public IReadOnlyList<Order> GetAll()
    {
        lock (_syncRoot)
        {
            return _orders.Select(Clone).ToList();
        }
    }

    public Order? GetById(int id)
    {
        lock (_syncRoot)
        {
            var order = _orders.FirstOrDefault(order => order.Id == id);
            return order is null ? null : Clone(order);
        }
    }

    public Order Create(Order order)
    {
        lock (_syncRoot)
        {
            var createdOrder = Clone(order);
            createdOrder.Id = _orders.Count == 0 ? 1 : _orders.Max(order => order.Id) + 1;
            _orders.Add(createdOrder);
            return Clone(createdOrder);
        }
    }

    public Order? Update(int id, Order order)
    {
        lock (_syncRoot)
        {
            var index = _orders.FindIndex(existingOrder => existingOrder.Id == id);
            if (index < 0)
            {
                return null;
            }

            var updatedOrder = Clone(order);
            updatedOrder.Id = id;
            _orders[index] = updatedOrder;
            return Clone(updatedOrder);
        }
    }

    public bool Delete(int id)
    {
        lock (_syncRoot)
        {
            var index = _orders.FindIndex(order => order.Id == id);
            if (index < 0)
            {
                return false;
            }

            _orders.RemoveAt(index);
            return true;
        }
    }

    private static Order Clone(Order order) =>
        new()
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Email = order.Email,
            ShippingAddress = order.ShippingAddress,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(Clone).ToList()
        };

    private static OrderItem Clone(OrderItem item) =>
        new()
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        };
}
