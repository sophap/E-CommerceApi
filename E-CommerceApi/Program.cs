using E_CommerceApi.Data;
using E_CommerceApi.Models;
using E_CommerceApi.Routes;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<E_CommerceDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOpenApi();

builder.Services
    .AddIdentity<Customer, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 6;

        options.Password.RequireDigit = true;

        options.Password.RequireUppercase = false;

        options.Password.RequireLowercase = false;

        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<E_CommerceDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "AdminOnly",
        policy =>
            policy.RequireRole("Admin"));

    options.AddPolicy(
        "CustomerOnly",
        policy =>
            policy.RequireRole("Customer"));
});

builder.Services
.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;

})

.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!))
        };
});

var app = builder.Build();

// ===========================
// SEED ROLES & ADMIN
// ===========================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
    .GetRequiredService<RoleManager<IdentityRole<int>>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<Customer>>();

    await DbSeeder.SeedRolesAsync(roleManager);
    await DbSeeder.SeedAdminAsync(userManager);
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();

        var logger = context.RequestServices
            .GetRequiredService<ILogger<Program>>();

        logger.LogError(
            feature?.Error,
            "Unhandled exception");

        context.Response.StatusCode = 500;

        await context.Response.WriteAsJsonAsync(new
        {
            Message = "Something went wrong."
        });
    });
});
// Configure the HTTP request pipeline.

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.MapScalarApiReference();

app.Use(async (context, next) =>
{
    var logger = context.RequestServices
        .GetRequiredService<ILogger<Program>>();

    logger.LogInformation(
        "{Method} {Path}",
        context.Request.Method,
        context.Request.Path);

    await next();

    logger.LogInformation(
        "Response {StatusCode}",
        context.Response.StatusCode);
});

app.MapAuthRoutes();
app.MapCategoryRoutes();
app.MapProductRoutes();
app.MapCustomerRoutes();
app.MapCartRoutes();
app.MapCartItemRoutes();
app.MapOrderRoutes();
app.MapPaymentRoutes();
app.MapReviewRoutes();

app.Run();
