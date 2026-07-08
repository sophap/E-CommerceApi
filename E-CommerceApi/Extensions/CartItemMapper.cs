using E_CommerceApi.DTOs.CartItem;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions
{
    public static class CartItemMapper
    {
        public static CartItemDto ToDto(this CartItem item)
        {
            return new CartItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "",               
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                TotalPrice = item.TotalPrice
            };
        }
    }
}
