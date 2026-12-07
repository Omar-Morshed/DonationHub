using DonationHub.Domain.Abstractions;

public static class CommonErrors
{
    public static readonly Error ValidationFailed = new("Validation.Failed", "One or more validation errors occurred.", ErrorType.Validation);
    public static readonly Error RateLimited = new("Common.RateLimited", "Too many requests. Try again later.", ErrorType.TooManyRequests);   // Sprint 3
    public static readonly Error Unexpected = new("Server.Error", "An unexpected error occurred.", ErrorType.Failure);                   // for 500 only
}