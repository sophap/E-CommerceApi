using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models;

public class Payment
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    public DateTime PaymentDate { get; set; }

    public int OrderId { get; set; }

    public Order? Order { get; set; }

    [MaxLength(100)]
    public string TransactionReference { get; set; } = Guid.NewGuid().ToString();
}
