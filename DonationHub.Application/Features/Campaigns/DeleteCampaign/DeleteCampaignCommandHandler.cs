using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign;

public class DeleteCampaignCommandHandler(IUnitOfWork _uow, TimeProvider timeProvider) : IRequestHandler<DeleteCampaignCommand, Result>
{
    public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
    {
        var existingCampaign = await _uow.CampaignRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingCampaign is null)
            return CampaignErrors.NotFound(request.Id);

        //! Soft Delete
        // existingCampaign.IsDeleted = true;
        // existingCampaign.DeletedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        var result = existingCampaign.Delete(timeProvider.GetUtcNow().UtcDateTime);
        if (!result.IsSuccess)
            return result.Error;

        // // Hard Delete !
        // // _uow.CampaignRepository.Remove(existingCampaign);

        await _uow.CompleteAsync(cancellationToken);

        return Result.Success();
    }

}
