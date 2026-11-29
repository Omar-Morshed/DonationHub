using DonationHub.Domain.Abstractions;

namespace DonationHub.Domain.Errors;

public static class CampaignErrors
{
    public static Error NotFound(Guid id) => Error.NotFound(
        "Campaign.NotFound",
        $"Campaign with ID '{id}' was not found.");

    public static Error NotActive(Guid id) => Error.Conflict(
        "Campaign.NotActive",
        $"Campaign '{id}' is not currently active.");

    public static Error HasDonations(Guid id) => Error.Conflict(
        "Campaign.HasDonations",
        $"Campaign '{id}' cannot be deleted because it has existing donations.");

    public static readonly Error InvalidGoalAmount = Error.Validation(
        "Campaign.InvalidGoalAmount",
        "Target goal amount must be greater than zero.");

    public static readonly Error EndDateInPast = Error.Validation(
        "Campaign.EndDateInPast",
        "Campaign end date must be in the future.");

    public static readonly Error CannotModifyClosed = Error.Conflict(
        "Campaign.CannotModifyClosed",
        "Completed or cancelled campaigns cannot be modified.");
}