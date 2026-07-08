using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Customer;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class CustomerRoutes
{
    public static void MapCustomerRoutes(this WebApplication app)
    {
        var customers = app.MapGroup("/customers");

        // GET ALL
        customers.MapGet("/", async (E_CommerceDbContext db) =>
        {
            var list = await db.Customers
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        // GET BY ID
        customers.MapGet("/{id:int}", async (int id, E_CommerceDbContext db) =>
        {
            var customer = await db.Customers.FindAsync(id);

            if (customer is null)
                return Results.NotFound();

            return Results.Ok(customer.ToDto());
        });

        // CREATE
        customers.MapPost("/", async (
            CreateCustomerDto dto,
            E_CommerceDbContext db) =>
        {
            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            if (await db.Customers.AnyAsync(c => c.Email == dto.Email))
                return Results.BadRequest(new
                {
                    message = "Email already exists."
                });

            var customer = new Customer
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            };

            db.Customers.Add(customer);

            await db.SaveChangesAsync();

            return Results.Created(
                $"/customers/{customer.Id}",
                customer.ToDto());
        });

        // UPDATE
        customers.MapPut("/{id:int}", async (
            int id,
            UpdateCustomerDto dto,
            E_CommerceDbContext db) =>
        {
            var customer = await db.Customers.FindAsync(id);

            if (customer is null)
                return Results.NotFound();

            customer.FirstName = dto.FirstName;
            customer.LastName = dto.LastName;
            customer.Email = dto.Email;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.Address = dto.Address;

            await db.SaveChangesAsync();

            return Results.Ok(customer.ToDto());
        });

        // DELETE
        customers.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db) =>
        {
            var customer = await db.Customers.FindAsync(id);

            if (customer is null)
                return Results.NotFound();

            db.Customers.Remove(customer);

            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        // SEARCH
        customers.MapGet("/search/{name}", async (
            string name,
            E_CommerceDbContext db) =>
        {
            var list = await db.Customers
                .Where(c =>
                    c.FirstName.Contains(name) ||
                    c.LastName.Contains(name))
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        // PAGINATION
        customers.MapGet("/paged", async (
            E_CommerceDbContext db,
            int page = 1,
            int pageSize = 10) =>
        {
            var list = await db.Customers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        //FILTER BY EMAIL
        customers.MapGet("/filter", async (
            E_CommerceDbContext db,
            string? email) =>
        {
            var query = db.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.Where(c =>
                            c.Email != null &&
                            c.Email.Contains(email));
            }
            return Results.Ok(
                await query
                    .Select(c => c.ToDto())
                    .ToListAsync());
        });
    }
}
