namespace E_CommerceApi.DTOs.Review;

public class ReviewDto
{
    public int Id { get; set; }

    public string Comment { get; set; } = "";

    public int Rating { get; set; }

    public DateTime CreatedAt { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = "";

    public int CustomerId { get; set; }

    public string CustomerFirstName { get; set; } = "";
    public string CustomerLastName { get; set; } = "";

}