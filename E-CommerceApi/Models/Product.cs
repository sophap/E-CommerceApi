namespace E_CommerceApi.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<Review> Reviews { get; set; } = [];

    public List<OrderItem> OrderItems { get; set; } = [];

    public List<CartItem> CartItems { get; set; } = [];
}
