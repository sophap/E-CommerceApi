using E_CommerceApi.DTOs.OrderItem;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class OrderItemMapper
{
    public static OrderItemDto ToDto(this OrderItem item)
    {
        return new OrderItemDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? "",            
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            TotalPrice = item.TotalPrice
        };
    }
}
