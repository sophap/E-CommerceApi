using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Order;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

    public static class OrderRoutes
    {
        public static void MapOrderRoutes(this WebApplication app)
        {
            var orders = app.MapGroup("/orders");

            // GET ALL
            orders.MapGet("/", async (E_CommerceDbContext db) =>
            {
                var list = await db.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                    .Select(o => o.ToDto())
                    .ToListAsync();

                return Results.Ok(list);
            });

            // GET BY ID
            orders.MapGet("/{id:int}", async (int id, E_CommerceDbContext db) =>
            {
                var order = await db.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order is null)
                    return Results.NotFound();

                return Results.Ok(order.ToDto());
            });

            // CREATE ORDER FROM CART
            orders.MapPost("/", async (
                CreateOrderDto dto,
                E_CommerceDbContext db) =>
            {
                var errors = ValidationHelper.Validate(dto);

                if (errors != null)
                    return Results.ValidationProblem(errors);

                var cart = await db.Carts
                    .Include(c => c.Customer)
                    .Include(c => c.CartItems)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.Id == dto.CartId);

                if (cart is null)
                    return Results.BadRequest(new
                    {
                        message = "Cart not found."
                    });

                if (!cart.CartItems.Any())
                    return Results.BadRequest(new
                    {
                        message = "Cart is empty."
                    });

                var order = new Order
                {
                    CustomerId = cart.CustomerId,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    TotalAmount = cart.TotalAmount
                };

                foreach (var item in cart.CartItems)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    });
                }

                db.Orders.Add(order);

                db.CartItems.RemoveRange(cart.CartItems);

                cart.TotalAmount = 0;

                await db.SaveChangesAsync();

                await db.Entry(order)
                    .Reference(o => o.Customer)
                    .LoadAsync();

                await db.Entry(order)
                    .Collection(o => o.OrderItems)
                    .Query()
                    .Include(i => i.Product)
                    .LoadAsync();

                return Results.Created(
                    $"/orders/{order.Id}",
                    order.ToDto());
            }).RequireAuthorization();

            // UPDATE STATUS
            orders.MapPut("/{id:int}", async (
                int id,
                UpdateOrderDto dto,
                E_CommerceDbContext db) =>
            {
                var order = await db.Orders.FindAsync(id);

                if (order is null)
                    return Results.NotFound();

                order.Status = dto.Status;

                await db.SaveChangesAsync();

                return Results.Ok();
            });

            // DELETE
            orders.MapDelete("/{id:int}", async (
                int id,
                E_CommerceDbContext db) =>
            {
                var order = await db.Orders.FindAsync(id);

                if (order is null)
                    return Results.NotFound();

                db.Orders.Remove(order);

                await db.SaveChangesAsync();

                return Results.NoContent();
            });

        //Filter by Status
        orders.MapGet("/filter", async (
            E_CommerceDbContext db,
            string? status) =>
        {
            var query = db.Orders
                .Include(o => o.Customer)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);

            return Results.Ok(
                await query
                    .Select(o => o.ToDto())
                    .ToListAsync());
        });

        //GET /orders/customer/1
        orders.MapGet("/customer/{customerId:int}", async (
            int customerId,
            E_CommerceDbContext db) =>
        {
            var orders = await db.Orders
                .Include(o => o.Customer)
                .Where(o => o.CustomerId == customerId)
                .Select(o => o.ToDto())
                .ToListAsync();

            return Results.Ok(orders);
        });

        //GET Pagination
        orders.MapGet("/paged", async (
            E_CommerceDbContext db,
            int page = 1,
            int pageSize = 10) =>
        {
            var orders = await db.Orders
                .Include(o => o.Customer)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => o.ToDto())
                .ToListAsync();

            return Results.Ok(orders);
        });
    }
}
