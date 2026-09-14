using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public sealed class CustomerService
{
    private readonly List<Customer> _customers =
    [
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FirstName = "Alex",
            LastName = "Johnson",
            Email = "alex.johnson@example.com",
            PhoneNumber = "+1 555 010 1001",
            Address = "123 Maple Street, Portland, OR 97205"
        },
        new()
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            FirstName = "Morgan",
            LastName = "Lee",
            Email = "morgan.lee@example.com",
            PhoneNumber = "+1 555 010 1002",
            Address = "456 Oak Avenue, Austin, TX 78701"
        },
        new()
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            FirstName = "Taylor",
            LastName = "Brown",
            Email = "taylor.brown@example.com",
            PhoneNumber = "+1 555 010 1003",
            Address = "789 Pine Road, Seattle, WA 98101"
        }
    ];
    private readonly Lock _syncRoot = new();

    public IReadOnlyList<Customer> GetAll()
    {
        lock (_syncRoot)
        {
            return _customers.Select(Clone).ToList();
        }
    }

    public Customer? GetById(Guid id)
    {
        lock (_syncRoot)
        {
            var customer = _customers.FirstOrDefault(customer => customer.Id == id);
            return customer is null ? null : Clone(customer);
        }
    }

    public Customer Create(Customer customer)
    {
        lock (_syncRoot)
        {
            var createdCustomer = Clone(customer);
            createdCustomer.Id = Guid.NewGuid();
            _customers.Add(createdCustomer);
            return Clone(createdCustomer);
        }
    }

    public Customer? Update(Guid id, Customer customer)
    {
        lock (_syncRoot)
        {
            var index = _customers.FindIndex(existingCustomer => existingCustomer.Id == id);
            if (index < 0)
            {
                return null;
            }

            var updatedCustomer = Clone(customer);
            updatedCustomer.Id = id;
            _customers[index] = updatedCustomer;
            return Clone(updatedCustomer);
        }
    }

    public bool Delete(Guid id)
    {
        lock (_syncRoot)
        {
            var index = _customers.FindIndex(customer => customer.Id == id);
            if (index < 0)
            {
                return false;
            }

            _customers.RemoveAt(index);
            return true;
        }
    }

    private static Customer Clone(Customer customer) =>
        new()
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            Address = customer.Address
        };
}
