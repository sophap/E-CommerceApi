using E_CommerceApi.DTOs.OrderItem;

namespace E_CommerceApi.DTOs.Order;

public class OrderDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = "";

    public DateTime OrderDate { get; set; }

    public string Status { get; set; } = "";

    public decimal TotalAmount { get; set; }

    public List<OrderItemDto> Items { get; set; } = [];
}
