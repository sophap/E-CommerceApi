using E_CommerceApi.DTOs.Payment;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class PaymentMapper
{
    public static PaymentDto ToDto(this Payment payment)
    {
        return new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            Status = payment.Status,
            PaymentDate = payment.PaymentDate,
            TransactionReference = payment.TransactionReference
        };
    }
}
