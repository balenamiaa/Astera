using Astera.Api.Models;

namespace Astera.Api.Abstractions;

/// <summary>
/// Provides session storage operations for BFF authentication.
/// </summary>
public interface IBffSessionStore
{
    /// <summary>
    /// Stores session data for the given session ID.
    /// </summary>
    Task SetSessionAsync(string sessionId, BffSessionData sessionData, CancellationToken ct = default);

    /// <summary>
    /// Retrieves session data for the given session ID.
    /// </summary>
    Task<BffSessionData?> GetSessionAsync(string sessionId, CancellationToken ct = default);

    /// <summary>
    /// Removes session data for the given session ID.
    /// </summary>
    Task RemoveSessionAsync(string sessionId, CancellationToken ct = default);

    /// <summary>
    /// Stores temporary login handshake data.
    /// </summary>
    Task SetLoginHandshakeAsync(string state, LoginHandshakeData handshakeData, CancellationToken ct = default);

    /// <summary>
    /// Retrieves and removes temporary login handshake data.
    /// </summary>
    Task<LoginHandshakeData?> ConsumeLoginHandshakeAsync(string state, CancellationToken ct = default);
}
