using System.Text.Json;
using Astera.Api.Abstractions;
using Astera.Api.Models;
using Astera.Shared;
using Astera.Shared.Models.Options;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace Astera.Api.Middlewares;

/// <summary>
/// Middleware that handles BFF authentication by converting session cookies to Bearer tokens.
/// </summary>
public sealed class BffAuthenticationMiddleware(
    IBffSessionStore sessionStore,
    ILogger<BffAuthenticationMiddleware> logger,
    IOptions<AuthOptions> authOptions,
    IHttpClientFactory httpClientFactory) : IMiddleware
{
    private readonly IBffSessionStore _sessionStore = sessionStore;
    private readonly ILogger<BffAuthenticationMiddleware> _logger = logger;
    private readonly AuthOptions _authOptions = authOptions.Value;
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient(GlobalConstants.BffHttpClientName);

    private static readonly Action<ILogger, int, Exception?> LogTokenRefreshFailure =
        LoggerMessage.Define<int>(
            LogLevel.Warning,
            new EventId(1, "TokenRefreshFailure"),
            "Failed to refresh token: {StatusCode}");

    private static readonly Action<ILogger, Exception?> LogTokenRefreshException =
        LoggerMessage.Define(
            LogLevel.Warning,
            new EventId(2, "TokenRefreshException"),
            "Error refreshing token");

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (!context.Request.Cookies.TryGetValue(GlobalConstants.SessionIdCookieName, out var sessionId) ||
            string.IsNullOrEmpty(sessionId))
        {
            await next(context);
            return;
        }

        var sessionData = await _sessionStore.GetSessionAsync(sessionId);
        if (sessionData is null)
        {
            context.Response.Cookies.Delete(GlobalConstants.SessionIdCookieName);
            await next(context);
            return;
        }

        if (sessionData.ExpiresAt <= DateTimeOffset.UtcNow.AddMinutes(5))
        {
            if (!string.IsNullOrEmpty(sessionData.RefreshToken))
            {
                var refreshedSession = await RefreshTokenAsync(sessionData);
                switch (refreshedSession)
                {
                    case not null:
                        await _sessionStore.SetSessionAsync(sessionId, refreshedSession);
                        sessionData = refreshedSession;
                        break;
                    case null:
                        await _sessionStore.RemoveSessionAsync(sessionId);
                        context.Response.Cookies.Delete(GlobalConstants.SessionIdCookieName);
                        await next(context);
                        return;
                }
            }
            else
            {
                await _sessionStore.RemoveSessionAsync(sessionId);
                context.Response.Cookies.Delete(GlobalConstants.SessionIdCookieName);
                await next(context);
                return;
            }
        }

        // Add Authorization header for JWT middleware
        context.Request.Headers.Authorization = $"Bearer {sessionData.AccessToken}";

        await next(context);
    }

    private async Task<BffSessionData?> RefreshTokenAsync(BffSessionData sessionData)
    {
        try
        {
            var content = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("grant_type", "refresh_token"),
                new KeyValuePair<string, string>("refresh_token", sessionData.RefreshToken!),
                new KeyValuePair<string, string>("client_id", _authOptions.ClientId),
                new KeyValuePair<string, string>("client_secret", _authOptions.ClientSecret)
            ]);

            var response = await _httpClient.PostAsync($"{_authOptions.AuthorityUrl}/oauth/token", content);
            if (!response.IsSuccessStatusCode)
            {
                LogTokenRefreshFailure(_logger, (int)response.StatusCode, null);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<JsonElement>(json);

            var accessToken = tokenResponse.GetProperty("access_token").GetString()!;
            var expiresIn = tokenResponse.GetProperty("expires_in").GetInt32();
            var refreshToken = tokenResponse.TryGetProperty("refresh_token", out var rtProp)
                ? rtProp.GetString()
                : sessionData.RefreshToken;

            return sessionData with
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresIn)
            };
        }
        catch (Exception ex)
        {
            LogTokenRefreshException(_logger, ex);
            return null;
        }
    }
}
