using E_CommerceApi.DTOs.Auth;
using E_CommerceApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace E_CommerceApi.Routes;

public static class AuthRoutes
{
    public static void MapAuthRoutes(this WebApplication app)
    {
        var auth = app.MapGroup("/auth");

        //Register Endpoint
        auth.MapPost("/register",
            async (
            RegisterDto dto,
            UserManager<Customer> userManager) =>
        {
            var customer = new Customer
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address
            };

            var result = await userManager.CreateAsync(
                customer,
                dto.Password);

            if (!result.Succeeded)
                return Results.BadRequest(result.Errors);

            await userManager.AddToRoleAsync(
                customer,
                "Customer");

            return Results.Ok();
        });

        //Login Endpoint
        auth.MapPost("/login",
            async (
                LoginDto dto,
                UserManager<Customer> userManager,
                IConfiguration config) =>
            {
                var customer = await userManager.FindByEmailAsync(dto.Email);

                if (customer == null)
                    return Results.Unauthorized();

                var valid = await userManager.CheckPasswordAsync(
                    customer,
                    dto.Password);

                if (!valid)
                    return Results.Unauthorized();

                // Create Claims
                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, customer.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, customer.Email!),
                    new Claim(ClaimTypes.Name, customer.FirstName,customer.LastName)
                };

                // Add Roles
                var roles = await userManager.GetRolesAsync(customer);

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                // Create Key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

                // Signing Credentials
                var creds = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

                // Create Token
                var token = new JwtSecurityToken(
                    issuer: config["Jwt:Issuer"],
                    audience: config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(2),
                    signingCredentials: creds);

                var jwt = new JwtSecurityTokenHandler()
                    .WriteToken(token);

                return Results.Ok(new
                {
                    token = jwt,
                    expiration = token.ValidTo,
                    customer = new
                    {
                        customer.Id,
                        customer.FirstName,
                        customer.LastName,
                        customer.Email,
                        Roles = roles
                    }
        });
    });


    }
}
