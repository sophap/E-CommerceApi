using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Payment;

public class UpdatePaymentDto
{
    [Required]
    public string Status { get; set; } = "";
}
