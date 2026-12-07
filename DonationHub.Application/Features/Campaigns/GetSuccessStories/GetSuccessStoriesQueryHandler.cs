using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetSuccessStories;

public class GetSuccessStoriesQueryHandler(IReadDbContext dbContext) : IRequestHandler<GetSuccessStoriesQuery, Result<IReadOnlyList<CampaignDto>>>
{
    public async Task<Result<IReadOnlyList<CampaignDto>>> Handle(GetSuccessStoriesQuery request, CancellationToken cancellationToken)
    {
        var completedCampaigns = dbContext.Campaigns
            .Where(c => c.Status == CampaignStatus.Completed);
        var completedCampaignsDto = await completedCampaigns.ProjectToType<CampaignDto>().ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CampaignDto>>.Success(completedCampaignsDto);
    }
}
