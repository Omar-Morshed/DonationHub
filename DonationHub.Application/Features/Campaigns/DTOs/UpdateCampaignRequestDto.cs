namespace DonationHub.Application.Features.Campaigns.DTOs;

// ده شكل الـ JSON Body اللي بيجي من الفرونت إند (من غير Id)
public record UpdateCampaignRequestDto(
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    DateTime EndDate,
    Guid CategoryId,
    byte[] RowVersion
);
