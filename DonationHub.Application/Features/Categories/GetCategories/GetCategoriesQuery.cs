using DonationHub.Domain.Abstractions;
using MediatR;
using DonationHub.Application.Features.Categories.DTOs;

namespace DonationHub.Application.Features.Categories.GetCategories;

public record GetCategoriesQuery() : IRequest<Result<IReadOnlyList<CategoryDto>>>;