using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetActiveCampaigns;

public class GetActiveCampaignsQueryHandler(IReadDbContext dbContext, TimeProvider timeProvider) : IRequestHandler<GetActiveCampaignsQuery, Result<IReadOnlyList<CampaignDto>>>
{
    public async Task<Result<IReadOnlyList<CampaignDto>>> Handle(GetActiveCampaignsQuery request, CancellationToken cancellationToken)
    {
        var utcNow = timeProvider.GetUtcNow().UtcDateTime;
        var activeCampaigns = dbContext.Campaigns
            .Where(c => c.Status == CampaignStatus.Active && c.EndDate > utcNow)
            .OrderBy(c => c.EndDate);
        var campaignsDto = await activeCampaigns
            .ProjectToType<CampaignDto>()
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CampaignDto>>.Success((IReadOnlyList<CampaignDto>)campaignsDto);
    }
}

