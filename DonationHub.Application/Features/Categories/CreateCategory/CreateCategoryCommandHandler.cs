using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Entities;
using Mapster;
using MediatR;

namespace DonationHub.Application.Features.Categories.CreateCategory;

public class CreateCategoryCommandHandler(IUnitOfWork _uow, TimeProvider timeProvider) : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
{

    public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var result = Category.Create(
                nameAr: request.NameAr,
                nameEn: request.NameEn,
                descriptionAr: request.DescriptionAr,
                descriptionEn: request.DescriptionEn,
                createdAt: timeProvider.GetUtcNow().UtcDateTime
            );

        if (!result.IsSuccess)
            return result.Error;

        await _uow.CategoryRepository.AddAsync(result.Data, cancellationToken);
        await _uow.CompleteAsync(cancellationToken);

        var categoryDto = result.Data.Adapt<CategoryDto>();

        return categoryDto;
    }

}
