namespace DonationHub.Application.Features.Categories.DTOs;

public record UpdateCategoryRequestDto(
    string NameAr,
    string NameEn,
    string? DescriptionAr,
    string? DescriptionEn
);