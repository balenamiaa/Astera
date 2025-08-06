namespace Astera.Client.Abstractions;

/// <summary>
/// Interface for providing bearer tokens for authentication.
/// This is optional and can be implemented by consumers for automatic token injection.
/// </summary>
public interface IBearerTokenProvider
{
    /// <summary>
    /// Gets the current bearer token.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The bearer token without the "Bearer " prefix.</returns>
    Task<string?> GetTokenAsync(CancellationToken ct = default);
}
