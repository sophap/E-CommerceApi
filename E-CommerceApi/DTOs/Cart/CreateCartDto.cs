using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Cart;

public class CreateCartDto
{
    [Required]
    public int CustomerId { get; set; }
}