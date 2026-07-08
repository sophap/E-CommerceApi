using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Product;

public class UpdateProductDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Url]
    public string ImageUrl { get; set; } = string.Empty;

    public int CategoryId { get; set; }
}
