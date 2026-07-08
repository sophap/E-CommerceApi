using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.CartItem;

public class CreateCartItemDto
{
    [Required]
    public int CartId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}
