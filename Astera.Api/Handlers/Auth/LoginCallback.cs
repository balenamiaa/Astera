using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using Astera.Api.Abstractions;
using Astera.Api.Models;
using Astera.Shared;
using Astera.Shared.Models.Options;
using Microsoft.Extensions.Options;
using NanoidDotNet;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Astera.Api.Handlers.Auth;

public static class LoginCallback
{
    private static readonly Action<ILogger, string, string?, Exception?> LogOAuthError =
           LoggerMessage.Define<string, string?>(
               LogLevel.Warning,
               new EventId(1, "OAuthError"),
               "OAuth error: {Error} - {Description}");

    private static readonly Action<ILogger, string, Exception?> LogInvalidStateReceived =
        LoggerMessage.Define<string>(
            LogLevel.Warning,
            new EventId(2, "InvalidStateReceived"),
            "Invalid or expired state: {State}");

    private static readonly Action<ILogger, Exception?> LogLoginCallbackException =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(3, "LoginCallbackException"),
            "Error during login callback");

    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGet(GlobalConstants.Routes.BffLoginCallback, Execute)
            .WithName(nameof(LoginCallback))
            .WithSummary("Handles OAuth callback from Auth0.")
            .WithDescription("Processes the authorization code from Auth0, exchanges it for tokens, creates a session, and sets a session cookie.")
            .Produces(StatusCodes.Status302Found)
            .Produces(StatusCodes.Status400BadRequest)
            .AllowAnonymous()
            .Stable();
    }

    public static async Task<IResult> Execute(
        string? code,
        string? state,
        string? error,
        [FromQuery(Name = "error_description")] string? errorDescription,
        IBffSessionStore sessionStore,
        IOptions<AuthOptions> authOptions,
        IHttpClientFactory httpClientFactory,
        HttpContext context,
        ILogger<Program> logger,
        LinkGenerator linkGenerator,
        CancellationToken ct = default)
    {
        if (!string.IsNullOrEmpty(error))
        {
            // Special case: redirect to verify email page if Auth0 requires email verification
            if (error == "access_denied" && 
                !string.IsNullOrEmpty(errorDescription) && 
                errorDescription.Contains("verify your email", StringComparison.OrdinalIgnoreCase))
            {
                return TypedResults.Redirect(GlobalConstants.Routes.VerifyEmailPage);
            }

            var combined = string.IsNullOrWhiteSpace(errorDescription)
                ? error
                : $"{error}: {errorDescription}";

            LogOAuthError(logger, error, errorDescription, null);
            return TypedResults.BadRequest($"Authentication failed: {combined}");
        }

        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state))
        {
            return TypedResults.BadRequest("Missing required parameters");
        }

        var handshakeData = await sessionStore.ConsumeLoginHandshakeAsync(state, ct);
        if (handshakeData is null)
        {
            LogInvalidStateReceived(logger, state, null);
            return TypedResults.BadRequest("Invalid or expired login attempt");
        }

        var options = authOptions.Value;
        var httpClient = httpClientFactory.CreateClient(GlobalConstants.BffHttpClientName);

        try
        {
            var tokenResponse = await ExchangeCodeForTokensAsync(
                httpClient,
                options,
                code,
                handshakeData.CodeVerifier,
                GetRedirectUri(context, linkGenerator),
                ct);

            if (tokenResponse is null)
            {
                return TypedResults.BadRequest("Failed to exchange authorization code");
            }

            var handler = new JwtSecurityTokenHandler();
            var accessToken = handler.ReadJwtToken(tokenResponse.AccessToken);
            var userId = accessToken.Subject;

            var sessionId = Nanoid.Generate();
            var sessionData = new BffSessionData
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(tokenResponse.ExpiresIn),
                UserId = userId
            };

            await sessionStore.SetSessionAsync(sessionId, sessionData, ct);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = sessionData.ExpiresAt
            };

            context.Response.Cookies.Append(GlobalConstants.SessionIdCookieName, sessionId, cookieOptions);

            return TypedResults.Redirect(handshakeData.ReturnUrl);
        }
        catch (Exception ex)
        {
            LogLoginCallbackException(logger, ex);
            return TypedResults.BadRequest("Authentication failed");
        }
    }

    public static string GetRedirectUri(HttpContext context, LinkGenerator linkGenerator)
    {
        return linkGenerator.GetUriByName(context, nameof(LoginCallback)) ?? throw new InvalidOperationException("Failed to generate redirect URI");
    }

    private static async Task<TokenResponse?> ExchangeCodeForTokensAsync(
        HttpClient httpClient,
        AuthOptions options,
        string code,
        string codeVerifier,
        string redirectUri,
        CancellationToken ct)
    {
        var content = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("client_id", options.ClientId),
            new KeyValuePair<string, string>("client_secret", options.ClientSecret),
            new KeyValuePair<string, string>("code", code),
            new KeyValuePair<string, string>("redirect_uri", redirectUri),
            new KeyValuePair<string, string>("code_verifier", codeVerifier),
            new KeyValuePair<string, string>("audience", options.Audience)
        ]);

        var response = await httpClient.PostAsync($"{options.AuthorityUrl}/oauth/token", content, ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var json = await response.Content.ReadAsStringAsync(ct);
        var tokenData = JsonSerializer.Deserialize<JsonElement>(json);

        return new TokenResponse
        {
            AccessToken = tokenData.GetProperty("access_token").GetString()!,
            RefreshToken = tokenData.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null,
            ExpiresIn = tokenData.GetProperty("expires_in").GetInt32()
        };
    }

    private sealed record TokenResponse
    {
        public required string AccessToken { get; init; }
        public string? RefreshToken { get; init; }
        public required int ExpiresIn { get; init; }
    }


}
