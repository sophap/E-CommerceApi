using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Review;

public class UpdateReviewDto
{
    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }
}
