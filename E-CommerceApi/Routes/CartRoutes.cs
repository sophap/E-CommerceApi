using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Cart;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class CartRoutes
{
    public static void MapCartRoutes(this WebApplication app)
    {
        var carts = app.MapGroup("/carts");

        // GET ALL
        carts.MapGet("/", async (E_CommerceDbContext db) =>
        {
            var list = await db.Carts
                .Include(c => c.Customer)
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        // GET CART
        carts.MapGet("/{id:int}", async (int id, E_CommerceDbContext db) =>
        {
            var cart = await db.Carts
                .Include(c => c.Customer)
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cart is null)
                return Results.NotFound();

            return Results.Ok(cart.ToDto());
        });

        // CREATE CART
        carts.MapPost("/", async (
            CreateCartDto dto,
            E_CommerceDbContext db) =>
        {
            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            if (!await db.Customers.AnyAsync(c => c.Id == dto.CustomerId))
                return Results.BadRequest(new
                {
                    message = "Customer not found."
                });

            var cart = new Cart
            {
                CustomerId = dto.CustomerId,
                TotalAmount = 0
            };

            db.Carts.Add(cart);

            await db.SaveChangesAsync();

            await db.Entry(cart)
                .Reference(c => c.Customer)
                .LoadAsync();

            return Results.Created($"/carts/{cart.Id}", cart.ToDto());
        }).RequireAuthorization("CustomerOnly");

        // DELETE
        carts.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db) =>
        {
            var cart = await db.Carts.FindAsync(id);

            if (cart is null)
                return Results.NotFound();

            db.Carts.Remove(cart);

            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
