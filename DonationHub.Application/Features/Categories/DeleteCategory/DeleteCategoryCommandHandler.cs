using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using MediatR;

namespace DonationHub.Application.Features.Categories.DeleteCategory;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly IUnitOfWork _uow;

    public DeleteCategoryCommandHandler(IUnitOfWork uow)
    {
        this._uow = uow;

    }
    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var existingCategory = await _uow.CategoryRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingCategory is null)
            return CategoryErrors.NotFound(request.Id);

        var hasCampaigns = await _uow.CategoryRepository.HasCampaignsAsync(existingCategory.Id, cancellationToken);
        if (hasCampaigns)
            return CategoryErrors.HasCampaigns(request.Id);
        _uow.CategoryRepository.Remove(existingCategory);
        await _uow.CompleteAsync(cancellationToken);

        return Result.Success();
    }
}
