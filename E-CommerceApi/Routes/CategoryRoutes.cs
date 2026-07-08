using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Category;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class CategoryRoutes
{
    public static void MapCategoryRoutes(this WebApplication app)
    {
        var categories = app.MapGroup("/categories");

        // GET ALL
        categories.MapGet("/", async (E_CommerceDbContext db) =>
        {
            var categories = await db.Categories
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(categories);
        });

        // GET BY ID
        categories.MapGet("/{id:int}", async (int id, E_CommerceDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);

            if (category is null)
                return TypedResults.NotFound();

            return Results.Ok(category.ToDto());
        });

        //GET search
        categories.MapGet("/search/{name}", async (
            string name,
            E_CommerceDbContext db) =>
        {
            var categories = await db.Categories
                .Where(c => c.Name.Contains(name))
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(categories);
        });

        //GET Pagination
        categories.MapGet("/paged", async (
            E_CommerceDbContext db,
            int page = 1,
            int pageSize = 10) =>
        {
            var categories = await db.Categories
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => c.ToDto())
                .ToListAsync();

            return Results.Ok(categories);
        });

        // CREATE
        categories.MapPost("/", async (
            CreateCategoryDto dto,
            E_CommerceDbContext db) =>
        {
            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            db.Categories.Add(category);

            await db.SaveChangesAsync();

            return Results.Created(
                $"/categories/{category.Id}",
                category.ToDto());
        }).RequireAuthorization("AdminOnly");

        // UPDATE
        categories.MapPut("/{id:int}", async (
            int id,
            UpdateCategoryDto dto,
            E_CommerceDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);

            if (category is null)
                return Results.NotFound();

            category.Name = dto.Name;
            category.Description = dto.Description;

            await db.SaveChangesAsync();

            return Results.Ok(category.ToDto());
        }).RequireAuthorization("AdminOnly");

        // DELETE
        categories.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);

            if (category is null)
                return Results.NotFound();

            db.Categories.Remove(category);

            await db.SaveChangesAsync();

            return Results.NoContent();
        }).RequireAuthorization("AdminOnly");
    }
}
