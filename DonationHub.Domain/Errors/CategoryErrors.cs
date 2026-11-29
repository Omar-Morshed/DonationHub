
using DonationHub.Domain.Abstractions;

namespace DonationHub.Domain.Errors;

public class CategoryErrors
{
    public static Error NotFound(Guid id) => Error.NotFound(
        "Category.NotFound",
        $"Category with ID '{id}' was not found.");

    public static Error HasCampaigns(Guid id) => Error.Conflict(
        "Category.HasCampaigns",
        $"Category with ID '{id}' cannot be deleted because it has associated campaigns.");

    public static Error DuplicateNameAr(string nameAr) => Error.Conflict(
        "Category.DuplicateNameAr",
        $"A category with Arabic name '{nameAr}' already exists.");

    public static Error DuplicateNameEn(string nameEn) => Error.Conflict(
        "Category.DuplicateNameEn",
        $"A category with English name '{nameEn}' already exists.");
}
