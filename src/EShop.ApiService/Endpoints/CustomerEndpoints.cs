using EShop.ApiService.Models;
using EShop.ApiService.Services;

namespace EShop.ApiService.Endpoints;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var customers = app.MapGroup("/api/customers")
            .WithTags("Customers");

        customers.MapGet("/", (CustomerService service) =>
            Results.Ok(service.GetAll()));

        customers.MapGet("/{id:guid}", (Guid id, CustomerService service) =>
        {
            var customer = service.GetById(id);
            return customer is null
                ? Results.NotFound()
                : Results.Ok(customer);
        });

        customers.MapPost("/", (Customer customer, CustomerService service) =>
        {
            var createdCustomer = service.Create(customer);
            return Results.Created($"/api/customers/{createdCustomer.Id}", createdCustomer);
        });

        customers.MapPut("/{id:guid}", (Guid id, Customer customer, CustomerService service) =>
        {
            var updatedCustomer = service.Update(id, customer);
            return updatedCustomer is null
                ? Results.NotFound()
                : Results.Ok(updatedCustomer);
        });

        customers.MapDelete("/{id:guid}", (Guid id, CustomerService service) =>
            service.Delete(id) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
