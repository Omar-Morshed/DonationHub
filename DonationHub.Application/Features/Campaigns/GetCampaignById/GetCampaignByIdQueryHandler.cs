using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public class GetCampaignByIdQueryHandler(IReadDbContext dbContext) : IRequestHandler<GetCampaignByIdQuery, Result<CampaignDto>>
{
    public async Task<Result<CampaignDto>> Handle(GetCampaignByIdQuery request, CancellationToken cancellationToken)
    {
        var existingCampaign = await dbContext.Campaigns
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (existingCampaign is null)
            return CampaignErrors.NotFound(request.Id);

        var campaignDto = existingCampaign.Adapt<CampaignDto>();
        return campaignDto;
    }
}
