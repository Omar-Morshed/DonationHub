using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Errors;
using Mapster;
using MediatR;

namespace DonationHub.Application.Features.Categories.UpdateCategory;

public class UpdateCategoryCommandHandler(IUnitOfWork _uow, TimeProvider timeProvider) : IRequestHandler<UpdateCategoryCommand, Result<CategoryDto>>
{
    public async Task<Result<CategoryDto>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var existingCategory = await _uow.CategoryRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingCategory is null)
            return CategoryErrors.NotFound(request.Id);

        // //! will the `adapt` replace the other existing field if not found in the source ?
        // var category = request.CategoryRequestDto.Adapt(existingCategory);
        var result = existingCategory.Update(
            nameAr: request.CategoryRequestDto.NameAr,
            nameEn: request.CategoryRequestDto.NameEn,
            descriptionAr: request.CategoryRequestDto.DescriptionAr,
            descriptionEn: request.CategoryRequestDto.DescriptionEn,
            utcNow: timeProvider.GetUtcNow().UtcDateTime
        );
        if (!result.IsSuccess)
            return result.Error;

        await _uow.CompleteAsync(cancellationToken);

        return existingCategory.Adapt<CategoryDto>();
    }

}
