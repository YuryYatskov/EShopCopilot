using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public sealed class ProductService
{
    private readonly List<Product> _products =
    [
        new()
        {
            Id = 1,
            Name = "Aurora Wireless Headphones",
            Description = "Noise-cancelling over-ear headphones with up to 30 hours of battery life.",
            Price = 129.99m,
            ImageUrl = "https://images.example.com/products/aurora-headphones.jpg"
        },
        new()
        {
            Id = 2,
            Name = "Nimbus Mechanical Keyboard",
            Description = "Compact RGB mechanical keyboard with hot-swappable tactile switches.",
            Price = 89.50m,
            ImageUrl = "https://images.example.com/products/nimbus-keyboard.jpg"
        },
        new()
        {
            Id = 3,
            Name = "Orbit Smartwatch",
            Description = "Fitness smartwatch with heart-rate monitoring, GPS, and seven-day battery life.",
            Price = 199.00m,
            ImageUrl = "https://images.example.com/products/orbit-smartwatch.jpg"
        },
        new()
        {
            Id = 4,
            Name = "PixelView 27-inch Monitor",
            Description = "QHD IPS monitor with a 165 Hz refresh rate and adjustable stand.",
            Price = 279.99m,
            ImageUrl = "https://images.example.com/products/pixelview-monitor.jpg"
        },
        new()
        {
            Id = 5,
            Name = "Terra USB-C Dock",
            Description = "Universal USB-C dock with dual-display support, Ethernet, and 100 W charging.",
            Price = 149.95m,
            ImageUrl = "https://images.example.com/products/terra-dock.jpg"
        }
    ];

    private readonly Lock _syncRoot = new();

    public IReadOnlyList<Product> GetAll()
    {
        lock (_syncRoot)
        {
            return _products.Select(Clone).ToList();
        }
    }

    public Product? GetById(int id)
    {
        lock (_syncRoot)
        {
            var product = _products.FirstOrDefault(product => product.Id == id);
            return product is null ? null : Clone(product);
        }
    }

    public Product Create(Product product)
    {
        lock (_syncRoot)
        {
            var createdProduct = Clone(product);
            createdProduct.Id = _products.Count == 0 ? 1 : _products.Max(product => product.Id) + 1;
            _products.Add(createdProduct);
            return Clone(createdProduct);
        }
    }

    public Product? Update(int id, Product product)
    {
        lock (_syncRoot)
        {
            var index = _products.FindIndex(existingProduct => existingProduct.Id == id);
            if (index < 0)
            {
                return null;
            }

            var updatedProduct = Clone(product);
            updatedProduct.Id = id;
            _products[index] = updatedProduct;
            return Clone(updatedProduct);
        }
    }

    public bool Delete(int id)
    {
        lock (_syncRoot)
        {
            var index = _products.FindIndex(product => product.Id == id);
            if (index < 0)
            {
                return false;
            }

            _products.RemoveAt(index);
            return true;
        }
    }

    private static Product Clone(Product product) =>
        new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl
        };
}
