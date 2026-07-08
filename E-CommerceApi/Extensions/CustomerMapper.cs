using E_CommerceApi.DTOs.Customer;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class CustomerMapper
{
    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            FullName = $"{customer.FirstName} {customer.LastName}",
            Email = customer.Email ?? string.Empty,
            PhoneNumber = customer.PhoneNumber ?? string.Empty,
            Address = customer.Address
        };
    }
}
