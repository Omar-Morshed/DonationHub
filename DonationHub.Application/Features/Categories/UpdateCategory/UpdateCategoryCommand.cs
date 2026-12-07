using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Categories.UpdateCategory;

public record UpdateCategoryCommand(
    Guid Id,
    UpdateCategoryRequestDto CategoryRequestDto
) : IRequest<Result<CategoryDto>>;