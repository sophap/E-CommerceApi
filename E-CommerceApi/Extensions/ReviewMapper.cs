using E_CommerceApi.DTOs.Review;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class ReviewMapper
{
    public static ReviewDto ToDto(this Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            Comment = review.Comment,
            Rating = review.Rating,
            CreatedAt = review.CreatedAt,
            ProductId = review.ProductId,
            ProductName = review.Product?.Name ?? "",
            CustomerId = review.CustomerId,
            CustomerFirstName = review.Customer?.FirstName ?? "",
            CustomerLastName = review.Customer?.LastName ?? ""
        };
    }
}
