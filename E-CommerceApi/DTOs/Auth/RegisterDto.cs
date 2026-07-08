using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.DTOs.Auth;

public class RegisterDto
{
    [Required]
    public string FirstName { get; set; } = "";

    [Required]
    public string LastName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    public string Address { get; set; } = "";
}
