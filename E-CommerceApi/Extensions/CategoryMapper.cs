using E_CommerceApi.DTOs.Category;
using E_CommerceApi.Models;

namespace E_CommerceApi.Extensions;

public static class CategoryMapper
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
    }
}
