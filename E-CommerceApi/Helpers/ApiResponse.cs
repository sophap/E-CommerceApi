using E_CommerceApi.DTOs.Product;

namespace E_CommerceApi.Helpers;

public class ApiResponse<T>
{
    public bool Success { get; set; }

    public string Message { get; set; } = "";

    public T? Data { get; set; }

}
