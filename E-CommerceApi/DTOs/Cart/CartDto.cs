using E_CommerceApi.DTOs.CartItem;
namespace E_CommerceApi.DTOs.Cart;

public class CartDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = "";

    public decimal TotalAmount { get; set; }

    public List<CartItemDto> Items { get; set; } = [];
}
