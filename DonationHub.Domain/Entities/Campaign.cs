using DonationHub.Domain.Enums;
using DonationHub.Domain.Interfaces;
using DonationHub.Domain.Errors;
using DonationHub.Domain.Abstractions;

namespace DonationHub.Domain.Entities;

public class Campaign : ISoftDeletable
{
    public Guid Id { get; private set; }
    public string TitleAr { get; private set; } = "";
    public string TitleEn { get; private set; } = "";
    public string DescriptionAr { get; private set; } = "";
    public string DescriptionEn { get; private set; } = "";
    public decimal GoalAmount { get; private set; }
    public decimal RaisedAmount { get; private set; }
    public DateTime EndDate { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; set; } = null!;
    public string? BannerFileName { get; private set; }
    public CampaignStatus Status { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public User User { get; set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    // public bool IsDeleted { get; private set; }
    public byte[] RowVersion { get; private set; } = [];// Concurrency Token توكن التزامن , used to avoid Race Condition

    public IReadOnlyList<Donation> Donations { get; set; } = new List<Donation>();
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public static Result<Campaign> Create(
        string titleAr,
        string titleEn,
        string descriptionAr,
        string descriptionEn,
        decimal goalAmount,
        DateTime endDate,
        Guid categoryId,
        Guid createdByUserId,
        DateTime utcNow
        )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titleAr);
        ArgumentException.ThrowIfNullOrWhiteSpace(titleEn);
        ArgumentException.ThrowIfNullOrWhiteSpace(descriptionAr);
        ArgumentException.ThrowIfNullOrWhiteSpace(descriptionEn);

        if (goalAmount <= 0)
            return CampaignErrors.InvalidGoalAmount;

        if (endDate <= utcNow)
            return CampaignErrors.EndDateInPast;

        if (categoryId == Guid.Empty)
            return CategoryErrors.NotFound(categoryId);

        if (createdByUserId == Guid.Empty)
            return UserErrors.NotFound(createdByUserId);

        return new Campaign
        {
            Id = Guid.NewGuid(),
            TitleAr = titleAr.Trim(),
            TitleEn = titleEn.Trim(),
            DescriptionAr = descriptionAr.Trim(),
            DescriptionEn = descriptionEn.Trim(),
            GoalAmount = goalAmount,
            RaisedAmount = 0,
            EndDate = endDate,
            CategoryId = categoryId,
            CreatedByUserId = createdByUserId,
            Status = CampaignStatus.Active,
            CreatedAt = utcNow,
            IsDeleted = false,
            RowVersion = []
        };
    }

    public Result Update(
        string titleAr,
        string titleEn,
        string descriptionAr,
        string descriptionEn,
        decimal goalAmount,
        DateTime endDate,
        DateTime utcNow,
        Guid categoryId
    )
    {
        if (Status != CampaignStatus.Active)
            return CampaignErrors.NotActive(Id);

        if (categoryId == Guid.Empty)
            return CategoryErrors.NotFound(categoryId);

        TitleAr = titleAr.Trim();
        TitleEn = titleEn.Trim();
        DescriptionAr = descriptionAr.Trim();
        DescriptionEn = descriptionEn.Trim();

        var goalAmountResult = SetGoalAmount(goalAmount);
        if (!goalAmountResult.IsSuccess)
            return goalAmountResult.Error;

        var endDateResult = SetEndDate(endDate, utcNow);
        if (!endDateResult.IsSuccess)
            return endDateResult.Error;

        CategoryId = categoryId;
        UpdatedAt = utcNow;

        return Result.Success();
    }

    public Result Delete(DateTime utcNow)
    {
        if (IsDeleted)
            return CampaignErrors.AlreadyDeleted;

        if (RaisedAmount > 0)
            return CampaignErrors.CannotDeleteWithDonations;

        IsDeleted = true;
        DeletedAtUtc = utcNow;

        return Result.Success();
    }

    public Result SetGoalAmount(decimal GoalAmount)
    {
        if (GoalAmount > 0 && GoalAmount >= RaisedAmount)
        {
            this.GoalAmount = GoalAmount;
            return true;
        }
        return CampaignErrors.InvalidGoalAmount;
    }

    public Result SetEndDate(DateTime EndDate, DateTime UtcNow)
    {
        if (UtcNow < EndDate)
        {
            this.EndDate = EndDate;
            this.UpdatedAt = UtcNow;
            return true;
        }
        return CampaignErrors.EndDateInPast;
    }

    public bool IncreaseRaisedAmount(decimal amount, DateTime UtcNow)
    {
        if (amount <= 0 || Status != CampaignStatus.Active || UtcNow > EndDate)
            return false;

        RaisedAmount += amount;
        if (RaisedAmount >= GoalAmount)
        {
            // close the campaign
            Status = CampaignStatus.Completed;
        }
        return true;
    }

}
