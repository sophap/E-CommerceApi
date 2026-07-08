using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Product;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class ProductRoutes
{
    public static void MapProductRoutes(this WebApplication app)
    {
        var products = app.MapGroup("/products");

        // GET ALL PRODUCTS
        products.MapGet("/", async (
            E_CommerceDbContext db,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            bool? inStock,
            ILogger<Program> logger) =>
        {
            logger.LogInformation("Retrieving all products");

            var query = db.Products.AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);

            if (inStock.HasValue)
                query = query.Where(p => p.StockQuantity > 0 == inStock);

            var products = await query
                .Include(p => p.Category)
                .Select(p => p.ToDto())
                .ToListAsync();

            logger.LogInformation(
                "Retrieved {Count} products",
                products.Count);

            return Results.Ok(products);
        });

        // GET PRODUCT BY ID
        products.MapGet("/{id:int}", async (
            int id,
            E_CommerceDbContext db,
            ILogger<Program> logger) =>
        {
            logger.LogInformation(
                "Retrieving product {Id}",
                id);

            var product = await db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
            {
                logger.LogWarning(
                    "Product {Id} not found",
                    id);

                return Results.NotFound();
            }

            return Results.Ok(product.ToDto());
        });

        //GET /products/search/laptop
        products.MapGet("/search/{keyword}", async (
            string keyword,
            E_CommerceDbContext db) =>
        {
            var products = await db.Products
                .Include(p => p.Category)
                .Where(p =>
                    p.Name.Contains(keyword) ||
                    p.Description.Contains(keyword))
                .Select(p => p.ToDto())
                .ToListAsync();

            return Results.Ok(products);
        });

        //GET /products/paged?page=1&pageSize=10
        products.MapGet("/paged", async (
            E_CommerceDbContext db,
            int page = 1,
            int pageSize = 10) =>
        {
            var products = await db.Products
                .Include(p => p.Category)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => p.ToDto())
                .ToListAsync();

            return Results.Ok(products);
        });

        // CREATE PRODUCT
        products.MapPost("/", async (
            CreateProductDto dto,
            E_CommerceDbContext db,
            ILogger<Program> logger) =>
        {
            logger.LogInformation(
                "Creating product {Name}",
                dto.Name);

            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            var category = await db.Categories.FindAsync(dto.CategoryId);

            if (category is null)
            {
                logger.LogWarning(
                    "Category {CategoryId} not found",
                    dto.CategoryId);

                return Results.BadRequest(new
                {
                    message = "Category does not exist."
                });
            }
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId
            };

            db.Products.Add(product);

            try
            {
                await db.SaveChangesAsync();

                logger.LogInformation(
                    "Product {Id} created successfully",
                    product.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Error saving product");

                return Results.Problem();
            }

            await db.Entry(product)
                .Reference(p => p.Category)
                .LoadAsync();

            return Results.Created(
                $"/products/{product.Id}",
                product.ToDto());
        }).RequireAuthorization("AdminOnly");

        // UPDATE PRODUCT
        products.MapPut("/{id:int}", async (
            int id,
            UpdateProductDto dto,
            E_CommerceDbContext db,ILogger<Program> logger) =>
        {
            logger.LogInformation(
                "Updating product {Id}",
                id);

            var product = await db.Products.FindAsync(id);

            if (product is null)
            {
                logger.LogWarning(
                    "Product {Id} not found",
                    id);

                return Results.NotFound();
            }

            var category = await db.Categories.FindAsync(dto.CategoryId);

            if (category is null)
                return Results.BadRequest(new
                {
                    message = "Category does not exist."
                });

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;

            try
            {
                await db.SaveChangesAsync();

                logger.LogInformation(
                    "Product {Id} updated successfully",
                    id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Error updating product");

                return Results.Problem();
            }
            await db.Entry(product)
                .Reference(p => p.Category)
                .LoadAsync();

            return Results.Ok(product.ToDto());
        }).RequireAuthorization("AdminOnly");

        // DELETE PRODUCT
        products.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db,
            ILogger<Program> logger) =>
        {
            logger.LogInformation(
                "Deleting product {Id}",
                id);
            var product = await db.Products.FindAsync(id);

            if (product is null)
            {
                logger.LogWarning(
                    "Product {Id} not found",
                    id);

                return Results.NotFound();
            }

            db.Products.Remove(product);

            try
            {
                await db.SaveChangesAsync();

                logger.LogInformation(
                    "Product {Id} deleted successfully",
                    id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Error deleting product");

                return Results.Problem();
            }
            return Results.NoContent();
        }).RequireAuthorization("AdminOnly");
    }
}