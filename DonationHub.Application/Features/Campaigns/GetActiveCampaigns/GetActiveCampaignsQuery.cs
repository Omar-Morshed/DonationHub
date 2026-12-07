using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetActiveCampaigns;

public record GetActiveCampaignsQuery : IRequest<Result<IReadOnlyList<CampaignDto>>>;
