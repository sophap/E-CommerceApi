using E_CommerceApi.Models;
using Microsoft.AspNetCore.Identity;

namespace E_CommerceApi.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAsync(
    RoleManager<IdentityRole<int>> roleManager)
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(
                new IdentityRole<int>
                {
                    Name = "Admin"
                });
        }

        if (!await roleManager.RoleExistsAsync("Customer"))
        {
            await roleManager.CreateAsync(
                new IdentityRole<int>
                {
                    Name = "Customer"
                }); ;
        }
    }

    public static async Task SeedAdminAsync(
    UserManager<Customer> userManager)
    {
        var email = "admin@shop.com";

        var admin = await userManager.FindByEmailAsync(email);


        if (admin != null)
            return;

        admin = new Customer
        {
            UserName = email,
            Email = email,
            FirstName = "System",
            LastName = "Administrator"

        };

        await userManager.CreateAsync(
            admin,
            "Admin123!");

        await userManager.AddToRoleAsync(
            admin,
            "Admin");
    }
}