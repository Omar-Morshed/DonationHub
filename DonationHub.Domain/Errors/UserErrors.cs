using DonationHub.Domain.Abstractions;

namespace DonationHub.Domain.Errors;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "Auth.InvalidCredentials",
        "Invalid email or password.");

    public static readonly Error InvalidRefreshToken = Error.Unauthorized(
        "Auth.InvalidRefreshToken",
        "The provided refresh token is invalid or has expired.");

    public static readonly Error RefreshTokenReuseDetected = Error.Unauthorized(
        "Auth.RefreshTokenReuseDetected",
        "Refresh token reuse was detected. All active sessions have been revoked.");

    public static readonly Error AccountDeactivated = Error.Forbidden(
        "Auth.AccountDeactivated",
        "This account has been deactivated.");

    public static readonly Error Unauthorized = Error.Unauthorized(
        "Auth.Unauthorized",
        "This account has is not authorized.");
}

public static class UserErrors
{
    public static Error NotFound(Guid id) => Error.NotFound(
        "User.NotFound",
        $"User with ID '{id}' was not found.");

    public static Error DuplicateEmail(string email) => Error.Conflict(
        "User.DuplicateEmail",
        $"An account with email '{email}' already exists.");

    public static Error InvalidRole(string role) => Error.Validation(
        "User.InvalidRole",
        $"The specified role '{role}' is invalid.");
}