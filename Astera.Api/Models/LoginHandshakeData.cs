namespace Astera.Api.Models;

/// <summary>
/// Temporary data stored during OAuth login handshake.
/// Used to validate state and handle PKCE flow.
/// </summary>
public sealed record LoginHandshakeData
{
    public required string CodeVerifier { get; init; }
    public required string ReturnUrl { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
