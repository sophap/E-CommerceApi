using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Payment;

public class CreatePaymentDto
{
    [Required]
    public int OrderId { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = "";
}
