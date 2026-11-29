using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Categories.DeleteCategory;

public record DeleteCategoryCommand(Guid Id) : IRequest<Result>;
