using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Payment;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class PaymentRoutes
{
    public static void MapPaymentRoutes(this WebApplication app)
    {
        var payments = app.MapGroup("/payments");

        // GET ALL
        payments.MapGet("/", async (E_CommerceDbContext db) =>
        {
            var list = await db.Payments
                .Select(p => p.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        // GET BY ID
        payments.MapGet("/{id:int}", async (int id, E_CommerceDbContext db) =>
        {
            var payment = await db.Payments.FindAsync(id);

            if (payment is null)
                return Results.NotFound();

            return Results.Ok(payment.ToDto());
        });

        //GET Filter
        payments.MapGet("/filter", async (
            E_CommerceDbContext db,
            string? status) =>
        {
            var query = db.Payments
                .Include(p => p.Order)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(p => p.Status == status);

            return Results.Ok(
                await query
                    .Select(p => p.ToDto())
                    .ToListAsync());
        });

        //GET Pagination
        payments.MapGet("/paged", async (
            E_CommerceDbContext db,
            int page = 1,
            int pageSize = 10) =>
        {
            var payments = await db.Payments
                .Include(p => p.Order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => p.ToDto())
                .ToListAsync();

            return Results.Ok(payments);
        });

        // CREATE PAYMENT
        payments.MapPost("/", async (
            CreatePaymentDto dto,
            E_CommerceDbContext db) =>
        {
            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            var order = await db.Orders
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

            if (order is null)
                return Results.BadRequest(new
                {
                    message = "Order not found."
                });

            if (order.Payment != null)
                return Results.BadRequest(new
                {
                    message = "Order has already been paid."
                });

            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                PaymentMethod = dto.PaymentMethod,
                Status = "Completed",
                PaymentDate = DateTime.UtcNow,
                TransactionReference = Guid.NewGuid().ToString()
            };

            db.Payments.Add(payment);

            order.Status = "Paid";

            await db.SaveChangesAsync();

            return Results.Created(
                $"/payments/{payment.Id}",
                payment.ToDto());
        }).RequireAuthorization("CustomerOnly");

        // UPDATE PAYMENT STATUS
        payments.MapPut("/{id:int}", async (
            int id,
            UpdatePaymentDto dto,
            E_CommerceDbContext db) =>
        {
            var payment = await db.Payments.FindAsync(id);

            if (payment is null)
                return Results.NotFound();

            payment.Status = dto.Status;

            await db.SaveChangesAsync();

            return Results.Ok(payment.ToDto());
        });

        // DELETE PAYMENT
        payments.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db) =>
        {
            var payment = await db.Payments.FindAsync(id);

            if (payment is null)
                return Results.NotFound();

            db.Payments.Remove(payment);

            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
