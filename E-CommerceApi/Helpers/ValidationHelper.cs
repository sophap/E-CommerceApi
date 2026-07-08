using System.ComponentModel.DataAnnotations;

namespace ECommerceApi.Helpers;

public static class ValidationHelper
{
    public static Dictionary<string, string[]>? Validate<T>(T model)
    {
        var context = new ValidationContext(model!);
        var results = new List<ValidationResult>();

        if (Validator.TryValidateObject(model!, context, results, true))
            return null;

        return results
            .GroupBy(x => x.MemberNames.FirstOrDefault() ?? "")
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.ErrorMessage!).ToArray());
    }
}