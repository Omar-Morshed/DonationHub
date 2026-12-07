using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign;

public record DeleteCampaignCommand(Guid Id) : IRequest<Result>;
