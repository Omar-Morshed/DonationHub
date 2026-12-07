using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public record GetCampaignByIdQuery(Guid Id) : IRequest<Result<CampaignDto>>;
