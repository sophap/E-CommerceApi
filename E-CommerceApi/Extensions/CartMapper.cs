using E_CommerceApi.DTOs.Cart;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class CartMapper
{
    public static CartDto ToDto(this Cart cart)
    {
        return new CartDto
        {
            Id = cart.Id,
            CustomerId = cart.CustomerId,
            CustomerName = $"{cart.Customer?.FirstName} {cart.Customer?.LastName}".Trim(),
            TotalAmount = cart.CartItems.Sum(i => i.TotalPrice),
            Items = cart.CartItems.Select(i => i.ToDto()).ToList()
        };
    }
}
