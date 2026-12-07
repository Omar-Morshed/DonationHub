using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public record CreateCampaignCommand(
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    decimal RaisedAmount,
    DateTime EndDate,
    Guid CategoryId
) : IRequest<Result<CampaignDto>>;
