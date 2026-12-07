using DonationHub.Domain.Enums;

namespace DonationHub.Application.Features.Campaigns.DTOs;

public record CampaignDto(
    Guid Id,
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    decimal RaisedAmount,
    DateTime EndDate,
    CampaignStatus Status,
    string? BannerFileName,
    byte[] RowVersion // 👈 مهم جداً عشان الفرونت إند يبعته تاني في UpdateCampaign!
);