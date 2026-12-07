using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetSuccessStories;

public record GetSuccessStoriesQuery() : IRequest<Result<IReadOnlyList<CampaignDto>>>;
