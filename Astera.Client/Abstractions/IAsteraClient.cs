using Astera.Shared.DTOs.Requests;
using Astera.Shared.DTOs.Responses;
using Astera.Shared.Models.Common.ApiResponse;

namespace Astera.Client.Abstractions;

/// <summary>
/// Interface for the Astera API client.
/// </summary>
public interface IAsteraClient
{
    /// <summary>
    /// Gets the status of the API.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The status response.</returns>
    Task<StatusResponse> GetStatusAsync(CancellationToken ct = default);

    /// <summary>
    /// Initiates the BFF login flow by redirecting to the login endpoint.
    /// </summary>
    /// <param name="returnUrl">Optional return URL after login.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Task representing the login operation.</returns>
    Task LoginAsync(string? returnUrl = null, CancellationToken ct = default);

    /// <summary>
    /// Logs out the current user by calling the logout endpoint.
    /// </summary>
    /// <param name="logoutFromAuth0">Whether to also logout from Auth0.</param>
    /// <param name="returnUrl">Optional return URL after logout.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Task representing the logout operation.</returns>
    Task LogoutAsync(bool logoutFromAuth0 = false, string? returnUrl = null, CancellationToken ct = default);

    /// <summary>
    /// Gets the current user's profile information using session-based authentication.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The self response wrapped in an API response.</returns>
    Task<ApiResponse<SelfResponse>> GetSelfAsync(CancellationToken ct = default);

    /// <summary>
    /// Onboards a new user using session-based authentication.
    /// </summary>
    /// <param name="request">The onboard user request.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The user response wrapped in an API response.</returns>
    Task<ApiResponse<UserResponse>> OnboardUserAsync(
        OnboardUserRequest request,
        CancellationToken ct = default);
}
