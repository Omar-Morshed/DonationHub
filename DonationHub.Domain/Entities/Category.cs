using System.ComponentModel;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using DonationHub.Domain.Interfaces;

namespace DonationHub.Domain.Entities;

public class Category : ISoftDeletable
{
    public Guid Id { get; private set; }
    public string NameAr { get; private set; } = "";
    public string NameEn { get; private set; } = "";
    public string DescriptionAr { get; private set; } = "";
    public string DescriptionEn { get; private set; } = "";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public IReadOnlyList<Campaign> Campaigns { get; set; } = new List<Campaign>();
    private Category()
    { }

    public static Result<Category> Create(
        string nameAr,
        string nameEn,
        string? descriptionAr,
        string? descriptionEn,
        DateTime createdAt
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameAr);
        ArgumentException.ThrowIfNullOrWhiteSpace(nameEn);

        return new Category()
        {
            Id = Guid.NewGuid(),
            NameAr = nameAr.Trim(),
            NameEn = nameEn.Trim(),
            DescriptionAr = descriptionAr?.Trim() ?? "",
            DescriptionEn = descriptionEn?.Trim() ?? "",
            CreatedAt = createdAt
        };
    }

    public Result Update(
        string nameAr,
        string nameEn,
        string? descriptionAr,
        string? descriptionEn,
        DateTime utcNow
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameAr);
        ArgumentException.ThrowIfNullOrWhiteSpace(nameEn);

        NameAr = nameAr.Trim();
        NameEn = nameEn.Trim();
        DescriptionAr = descriptionAr?.Trim() ?? string.Empty;
        DescriptionEn = descriptionEn?.Trim() ?? string.Empty;
        UpdatedAt = utcNow;

        return Result.Success();
    }

    public Result Delete(DateTime utcNow)
    {
        if (IsDeleted)
            return Error.Failure("Category.Delete", "Can't delete a deleted category.");

        IsDeleted = true;
        DeletedAtUtc = utcNow;
        return Result.Success();
    }
}
