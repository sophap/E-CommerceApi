using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Review;
using E_CommerceApi.Extensions;
using E_CommerceApi.Models;
using ECommerceApi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Routes;

public static class ReviewRoutes
{
    public static void MapReviewRoutes(this WebApplication app)
    {
        var reviews = app.MapGroup("/reviews");

        // GET ALL
        reviews.MapGet("/", async (E_CommerceDbContext db) =>
        {
            var list = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .Select(r => r.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        // GET ALL Filter by Rating
        reviews.MapGet("/filter", async (
            E_CommerceDbContext db,
            int? rating) =>
        {
            var query = db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .AsQueryable();

            if (rating.HasValue)
                query = query.Where(r => r.Rating == rating);

            return Results.Ok(
                await query
                    .Select(r => r.ToDto())
                    .ToListAsync());
        });

        // GET BY ID
        reviews.MapGet("/{id:int}", async (int id, E_CommerceDbContext db) =>
        {
            var review = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null)
                return Results.NotFound();

            return Results.Ok(review.ToDto());
        });
      

        //GET Search Comments
        reviews.MapGet("/search/{keyword}", async (
            string keyword,
            E_CommerceDbContext db) =>
        {
            var reviews = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .Where(r => r.Comment.Contains(keyword))
                .Select(r => r.ToDto())
                .ToListAsync();

            return Results.Ok(reviews);
        });

        //GET Pagination
        reviews.MapGet("/paged", async (
            E_CommerceDbContext db,
            int page = 1,
            int pageSize = 10) =>
        {
            var reviews = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => r.ToDto())
                .ToListAsync();

            return Results.Ok(reviews);
        });

        // CREATE
        reviews.MapPost("/", async (CreateReviewDto dto, E_CommerceDbContext db) =>
        {
            var errors = ValidationHelper.Validate(dto);

            if (errors != null)
                return Results.ValidationProblem(errors);

            var product = await db.Products.FindAsync(dto.ProductId);

            if (product is null)
                return Results.BadRequest(new
                {
                    message = "Product not found."
                });

            var customer = await db.Customers.FindAsync(dto.CustomerId);

            if (customer is null)
                return Results.BadRequest(new
                {
                    message = "Customer not found."
                });

            var review = new Review
            {
                Comment = dto.Comment,
                Rating = dto.Rating,
                ProductId = dto.ProductId,
                CustomerId = dto.CustomerId
            };

            db.Reviews.Add(review);

            await db.SaveChangesAsync();

            await db.Entry(review).Reference(r => r.Product).LoadAsync();
            await db.Entry(review).Reference(r => r.Customer).LoadAsync();

            return Results.Created(
                $"/reviews/{review.Id}",
                review.ToDto());
        }).RequireAuthorization("CustomerOnly");

        // UPDATE
        reviews.MapPut("/{id:int}", async (
            int id,
            UpdateReviewDto dto,
            E_CommerceDbContext db) =>
        {
            var review = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null)
                return Results.NotFound();

            review.Comment = dto.Comment;
            review.Rating = dto.Rating;

            await db.SaveChangesAsync();

            return Results.Ok(review.ToDto());
        });

        // DELETE
        reviews.MapDelete("/{id:int}", async (
            int id,
            E_CommerceDbContext db) =>
        {
            var review = await db.Reviews.FindAsync(id);

            if (review is null)
                return Results.NotFound();

            db.Reviews.Remove(review);

            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        // REVIEWS FOR PRODUCT
        reviews.MapGet("/product/{productId:int}", async (
            int productId,
            E_CommerceDbContext db) =>
        {
            var list = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .Where(r => r.ProductId == productId)
                .Select(r => r.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });

        // REVIEWS BY CUSTOMER
        reviews.MapGet("/customer/{customerId:int}", async (
            int customerId,
            E_CommerceDbContext db) =>
        {
            var list = await db.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .Where(r => r.CustomerId == customerId)
                .Select(r => r.ToDto())
                .ToListAsync();

            return Results.Ok(list);
        });
    }
}
