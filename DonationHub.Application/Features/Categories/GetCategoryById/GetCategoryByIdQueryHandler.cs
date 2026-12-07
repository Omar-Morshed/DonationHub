using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.GetCategoryById;

public class GetCategoryByIdQueryHandler(IReadDbContext dbContext) : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDto>>
{
    public async Task<Result<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var existingCategory = dbContext.Categories
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoryDto(
                c.Id,
                c.NameAr,
                c.NameEn,
                c.DescriptionAr,
                c.DescriptionEn)
            );
        if (existingCategory is null)
            return CategoryErrors.NotFound(request.Id);

        return existingCategory.Adapt<CategoryDto>();
    }
}
