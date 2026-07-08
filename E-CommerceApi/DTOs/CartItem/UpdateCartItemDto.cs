using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.CartItem;

public class UpdateCartItemDto
{
    [Range(1, 100)]
    public int Quantity { get; set; }
}
