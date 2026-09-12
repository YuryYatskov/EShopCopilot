using EShop.ApiService.Models;
using EShop.ApiService.Services;

namespace EShop.ApiService.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders")
            .WithTags("Orders");

        orders.MapGet("/", (OrderService service) =>
            Results.Ok(service.GetAll().Select(ToPublicOrder)));

        orders.MapGet("/{id:int}", (int id, OrderService service) =>
        {
            var order = service.GetById(id);
            return order is null
                ? Results.NotFound()
                : Results.Ok(ToPublicOrder(order));
        });

        orders.MapPost("/", (Order order, OrderService service) =>
        {
            var createdOrder = service.Create(order);
            return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
        });

        orders.MapPut("/{id:int}", (int id, Order order, OrderService service) =>
        {
            var updatedOrder = service.Update(id, order);
            return updatedOrder is null
                ? Results.NotFound()
                : Results.Ok(updatedOrder);
        });

        orders.MapDelete("/{id:int}", (int id, OrderService service) =>
            service.Delete(id) ? Results.NoContent() : Results.NotFound());

        return app;
    }

    private static object ToPublicOrder(Order order) =>
        new
        {
            order.Id,
            order.TotalAmount,
            order.Status,
            order.CreatedAt,
            order.Items
        };
}
