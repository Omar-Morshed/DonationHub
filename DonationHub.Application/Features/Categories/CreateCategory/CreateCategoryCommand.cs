using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Categories.CreateCategory;

public record CreateCategoryCommand(
    string NameAr,
    string NameEn,
    string DescriptionAr,
    string DescriptionEn
) : IRequest<Result<CategoryDto>>;

