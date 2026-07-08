using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Customer;

public class UpdateCustomerDto
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = "";

    public string Address { get; set; } = "";
}
