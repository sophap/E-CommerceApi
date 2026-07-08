using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Cart;
using E_CommerceApi.DTOs.CartItem;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class CartItemRoutes
{
    public static void MapCartItemRoutes(this WebApplication app)
    {
        var items = app.MapGroup("/cartitems");

        // ADD ITEM
        items.MapPost("/", async (
            CreateCartItemDto dto,
            E_CommerceDbContext db) =>
        {
            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            var cart = await db.Carts.FindAsync(dto.CartId);

            if (cart is null)
                return Results.BadRequest(new
                {
                    message = "Cart not found."
                });

            var product = await db.Products.FindAsync(dto.ProductId);

            if (product is null)
                return Results.BadRequest(new
                {
                   Message = "Product not found." 
                });

            var item = new CartItem
            {
                CartId = dto.CartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * dto.Quantity
            };

            db.CartItems.Add(item);

            cart.TotalAmount += item.TotalPrice;

            await db.SaveChangesAsync();

            return Results.Created($"/cartitems/{item.Id}", item.Id);
        });

        // UPDATE QUANTITY
        items.MapPut("/{id:int}", async (
            int id,
            UpdateCartItemDto dto,
            E_CommerceDbContext db) =>
        {
            var item = await db.CartItems
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item is null)
                return Results.NotFound();

            item.Quantity = dto.Quantity;

            item.TotalPrice = item.UnitPrice * dto.Quantity;

            await db.SaveChangesAsync();

            return Results.Ok(item.ToDto());
        });

        // DELETE ITEM
        items.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db) =>
        {
            var item = await db.CartItems
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item is null)
                return Results.NotFound();

            db.CartItems.Remove(item);

            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}