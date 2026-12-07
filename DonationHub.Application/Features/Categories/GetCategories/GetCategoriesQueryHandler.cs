using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DonationHub.Application.Features.Categories.DTOs;

namespace DonationHub.Application.Features.Categories.GetCategories;

public class GetCategoriesQueryHandler(IReadDbContext dbContext) : IRequestHandler<GetCategoriesQuery, Result<IReadOnlyList<CategoryDto>>>
{

    public async Task<Result<IReadOnlyList<CategoryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categoryListDto = await dbContext.Categories
            .OrderBy(c => c.NameEn)
            .Select(c => new CategoryDto(
                c.Id,
                c.NameAr,
                c.NameEn,
                c.DescriptionAr,
                c.DescriptionEn)
            )
            .ToListAsync(cancellationToken);
        return Result<IReadOnlyList<CategoryDto>>.Success(categoryListDto);
    }
}
