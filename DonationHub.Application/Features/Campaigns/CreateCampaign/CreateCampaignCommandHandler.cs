using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Errors;
using Mapster;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public class CreateCampaignCommandHandler(IUnitOfWork _uow, TimeProvider timeProvider, ICurrentUser currentUser) : IRequestHandler<CreateCampaignCommand, Result<CampaignDto>>
{
    public async Task<Result<CampaignDto>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return AuthErrors.Unauthorized;

        var categoryId = request.CategoryId;
        var existingCategory = await _uow.CategoryRepository.GetByIdAsync(categoryId, cancellationToken);

        if (existingCategory is null)
            return CategoryErrors.NotFound(categoryId);

        var campaignResult = Campaign.Create(
            titleAr: request.TitleAr,
            titleEn: request.TitleEn,
            descriptionAr: request.DescriptionAr,
            descriptionEn: request.DescriptionEn,
            goalAmount: request.GoalAmount,
            endDate: request.EndDate,
            categoryId: request.CategoryId,
            createdByUserId: currentUser.UserId.Value,
            utcNow: timeProvider.GetUtcNow().UtcDateTime
        );

        if (!campaignResult.IsSuccess)
            return campaignResult.Error;

        await _uow.CampaignRepository.AddAsync(campaignResult.Data, cancellationToken);
        await _uow.CompleteAsync(cancellationToken);

        return campaignResult.Data.Adapt<CampaignDto>();
    }

}
