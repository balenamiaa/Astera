namespace Astera.Api.Models;

/// <summary>
/// Represents session data stored in Redis for BFF authentication.
/// Contains tokens and expiration information.
/// </summary>
public sealed record BffSessionData
{
    public required string AccessToken { get; init; }
    public string? RefreshToken { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required string UserId { get; init; }
}
