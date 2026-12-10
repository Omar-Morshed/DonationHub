using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using MediatR;

namespace DonationHub.Application.Features.Categories.DeleteCategory;

public class DeleteCategoryCommandHandler(IUnitOfWork _uow, TimeProvider timeProvider) : IRequestHandler<DeleteCategoryCommand, Result>
{
    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var existingCategory = await _uow.CategoryRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingCategory is null)
            return CategoryErrors.NotFound(request.Id);

        var hasCampaigns = await _uow.CategoryRepository.HasCampaignsAsync(existingCategory.Id, cancellationToken);
        if (hasCampaigns)
            return CategoryErrors.HasCampaigns(request.Id);

        var deleteResult = existingCategory.Delete(timeProvider.GetUtcNow().UtcDateTime);
        if (!deleteResult.IsSuccess)
            return deleteResult.Error;
        // _uow.CategoryRepository.Remove(existingCategory);
        await _uow.CompleteAsync(cancellationToken);

        return Result.Success();
    }
}
