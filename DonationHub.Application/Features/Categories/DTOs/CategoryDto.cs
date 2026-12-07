using DonationHub.Domain.Entities;

namespace DonationHub.Application.Features.Categories.DTOs;

public record CategoryDto(
    Guid Id,
    string NameAr,
    string NameEn,
    string? DescriptionAr,
    string? DescriptionEn
);
