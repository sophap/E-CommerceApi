using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Order;

public class UpdateOrderDto
{
    [Required]
    public string Status { get; set; } = "";
}
