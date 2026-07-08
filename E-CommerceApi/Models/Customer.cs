using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models;

public class Customer : IdentityUser<int>
{

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public Cart? Cart { get; set; }

    public List<Order> Orders { get; set; } = [];

    public List<Review> Reviews { get; set; } = [];
}
