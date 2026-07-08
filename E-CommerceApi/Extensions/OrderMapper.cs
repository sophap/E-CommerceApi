using E_CommerceApi.DTOs.Order;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class OrderMapper
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CustomerName = $"{order.Customer?.FirstName} {order.Customer?.LastName}".Trim(),
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount,

            Items = order.OrderItems
                .Select(i => i.ToDto())
                .ToList()
        };
    }
}
