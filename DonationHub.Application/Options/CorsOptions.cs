using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Options;

public sealed class CorsOptions
{
    public const string SectionName = "Cors";
    public const string PolicyName = "FrontendPolicy";

    [Required]
    [MinLength(1, ErrorMessage = "At least one allowed origin must be configured for CORS.")]
    public string[] AllowedOrigins { get; init; } = [];
}