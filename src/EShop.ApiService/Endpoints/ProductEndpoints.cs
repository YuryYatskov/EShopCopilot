using EShop.ApiService.Models;
using EShop.ApiService.Services;

namespace EShop.ApiService.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/api/products")
            .WithTags("Products");

        products.MapGet("/", (ProductService service) =>
            Results.Ok(service.GetAll()));

        products.MapGet("/{id:int}", (int id, ProductService service) =>
        {
            var product = service.GetById(id);
            return product is null
                ? Results.NotFound()
                : Results.Ok(product);
        });

        products.MapPost("/", (Product product, ProductService service) =>
        {
            var createdProduct = service.Create(product);
            return Results.Created($"/api/products/{createdProduct.Id}", createdProduct);
        });

        products.MapPut("/{id:int}", (int id, Product product, ProductService service) =>
        {
            var updatedProduct = service.Update(id, product);
            return updatedProduct is null
                ? Results.NotFound()
                : Results.Ok(updatedProduct);
        });

        products.MapDelete("/{id:int}", (int id, ProductService service) =>
            service.Delete(id) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
