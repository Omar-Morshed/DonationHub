using DonationHub.Domain.Abstractions;

namespace DonationHub.Domain.Errors;

public static class DonationErrors
{
    public static Error NotFound(Guid id) => Error.NotFound(
        "Donation.NotFound",
        $"Donation with ID '{id}' was not found.");

    public static readonly Error InvalidAmount = Error.Validation(
        "Donation.InvalidAmount",
        "Donation amount must be greater than zero.");

    public static Error CampaignClosed(Guid campaignId) => Error.Conflict(
        "Donation.CampaignClosed",
        $"Campaign '{campaignId}' is closed and no longer accepting donations.");

    public static Error CampaignGoalReached(Guid campaignId) => Error.Conflict(
        "Donation.CampaignGoalReached",
        $"Campaign '{campaignId}' has already reached its target amount.");
}