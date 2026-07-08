using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Order;

public class CreateOrderDto
{
    [Required]
    public int CartId { get; set; }
}
