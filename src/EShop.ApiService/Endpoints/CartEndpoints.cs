using EShop.ApiService.Models;
using EShop.ApiService.Services;

namespace EShop.ApiService.Endpoints;

public static class CartEndpoints
{
    public static IEndpointRouteBuilder MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var carts = app.MapGroup("/api/carts/{cartId}")
            .WithTags("Shopping Cart");

        carts.MapGet("/", (string cartId, ShoppingCartService service) =>
        {
            try
            {
                return Results.Ok(service.GetOrCreate(cartId));
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(exception.Message);
            }
            catch (InvalidOperationException)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });

        carts.MapPost("/items", (string cartId, AddCartItemRequest request, ShoppingCartService service) =>
        {
            try
            {
                var cart = service.AddItem(cartId, request.ProductId, request.Quantity);
                return cart is null
                    ? Results.NotFound($"Product {request.ProductId} was not found.")
                    : Results.Ok(cart);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(exception.Message);
            }
            catch (InvalidOperationException)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });

        carts.MapPut("/items/{productId:int}", (string cartId, int productId, UpdateCartItemRequest request, ShoppingCartService service) =>
        {
            try
            {
                var cart = service.UpdateItem(cartId, productId, request.Quantity);
                return cart is null
                    ? Results.NotFound($"Cart item {productId} was not found.")
                    : Results.Ok(cart);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(exception.Message);
            }
            catch (InvalidOperationException)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });

        carts.MapDelete("/items/{productId:int}", (string cartId, int productId, ShoppingCartService service) =>
        {
            try
            {
                return service.RemoveItem(cartId, productId)
                    ? Results.NoContent()
                    : Results.NotFound($"Cart item {productId} was not found.");
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(exception.Message);
            }
            catch (InvalidOperationException)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });

        carts.MapPost("/checkout", (string cartId, CheckoutRequest request, ShoppingCartService service) =>
        {
            try
            {
                var result = service.Checkout(cartId, request);
                if (result.HasMissingProduct)
                {
                    return Results.NotFound("One or more products in the cart are no longer available.");
                }

                return result.IsEmpty
                    ? Results.Conflict("The cart is empty or has already been checked out.")
                    : Results.Created($"/api/orders/{result.Order!.Id}", result.Order);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(exception.Message);
            }
            catch (InvalidOperationException)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });

        return app;
    }
}
