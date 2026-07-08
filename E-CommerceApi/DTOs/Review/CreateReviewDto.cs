using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Review;

public class CreateReviewDto
{
    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    public int ProductId { get; set; }

    public int CustomerId { get; set; }
}
