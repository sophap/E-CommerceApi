using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models;

public class Review
{
    public int Id { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }
}
