using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Options;

public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimiting";

    [Range(1, 100_000)]
    public int GlobalPermitLimit { get; init; } = 100;

    [Range(1, 10_000)]
    public int AuthPermitLimit { get; init; } = 10;

    [Range(1, 10_000)]
    public int DonationsPermitLimit { get; init; } = 20;
}