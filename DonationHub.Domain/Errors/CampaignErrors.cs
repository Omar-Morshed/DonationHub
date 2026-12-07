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

    public static readonly Error ConcurrencyException = Error.Conflict(
        "Campaign.ConcurrencyException",
        "There are a conflict between the update versions"
    );

    public static readonly Error AlreadyDeleted = Error.Conflict(
        "Campaign.AlreadyDeleted",
        "The campaign is already deleted."
    );
    public static readonly Error CannotDeleteWithDonations = Error.Conflict(
        "Campaign.CannotDeleteWithDonations",
        "The campaign has a donations, It can't be deleted."
    );
}