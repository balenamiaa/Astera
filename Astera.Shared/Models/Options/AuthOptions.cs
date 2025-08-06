using System.ComponentModel.DataAnnotations;

namespace Astera.Shared.Models.Options;

public sealed class AuthOptions
{
    public const string SectionName = "Auth0";

    [Url]
    [Required]
    [StringLength(100)]
    public required string AuthorityUrl { get; init; }

    [Required]
    public required string Audience { get; init; }

    [Required]
    public required string ClientId { get; init; }

    [Required]
    public required string ClientSecret { get; init; }

    public string[] OnboardingSkippedPaths { get; init; } = [];
}
