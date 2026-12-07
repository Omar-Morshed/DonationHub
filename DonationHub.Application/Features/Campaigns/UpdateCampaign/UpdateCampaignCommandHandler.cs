using System.Data;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign;

public class UpdateCampaignCommandHandler(IUnitOfWork _uow, TimeProvider timeProvider) : IRequestHandler<UpdateCampaignCommand, Result<CampaignDto>>
{
    public async Task<Result<CampaignDto>> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
    {
        var existingCampaign = await _uow.CampaignRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingCampaign is null)
            return CampaignErrors.NotFound(request.Id);

        // (تحسين بسيط: نفحص التصنيف لو اتغير بس عشان منعملش Query زيادة عالفاضي)
        if (existingCampaign.CategoryId != request.CategoryId)
        {
            var existingCategory = await _uow.CategoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
            if (existingCategory is null)
                return CategoryErrors.NotFound(request.CategoryId);
        }

        var result = existingCampaign.Update(
            titleAr: request.TitleAr,
            titleEn: request.TitleEn,
            descriptionAr: request.DescriptionAr,
            descriptionEn: request.DescriptionEn,
            goalAmount: request.GoalAmount,
            endDate: request.EndDate,
            utcNow: timeProvider.GetUtcNow().UtcDateTime,
            categoryId: request.CategoryId
        );
        if (!result.IsSuccess)
            return result.Error;

        _uow.SetOriginalRowVersion(existingCampaign, request.RowVersion);

        try
        {
            await _uow.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return CampaignErrors.ConcurrencyException;
        }
        return existingCampaign.Adapt<CampaignDto>();
    }
}
