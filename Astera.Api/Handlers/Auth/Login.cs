using System.Web;
using Astera.Api.Abstractions;
using Astera.Api.Helpers;
using Astera.Api.Models;
using Astera.Shared;
using Astera.Shared.Models.Options;
using Microsoft.Extensions.Options;
using NanoidDotNet;
using Scalar.AspNetCore;

namespace Astera.Api.Handlers.Auth;

public static class Login
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGet(GlobalConstants.Routes.BffLogin, Execute)
            .WithName(nameof(Login))
            .WithSummary("Initiates OAuth login flow with Auth0.")
            .WithDescription("Starts the OAuth 2.0 authorization code flow with PKCE. Generates state and code verifier, stores them in session, and redirects to Auth0.")
            .Produces(StatusCodes.Status302Found)
            .Produces(StatusCodes.Status400BadRequest)
            .AllowAnonymous()
            .Stable();
    }

    public static async Task<IResult> Execute(
        string? returnUrl,
        IBffSessionStore sessionStore,
        IOptions<AuthOptions> authOptions,
        HttpContext context,
        LinkGenerator linkGenerator,
        CancellationToken ct = default)
    {
        var options = authOptions.Value;
        returnUrl ??= "/";

        // Generate PKCE parameters
        var codeVerifier = PkceHelper.GenerateCodeVerifier();
        var codeChallenge = PkceHelper.GenerateCodeChallenge(codeVerifier);
        var state = Nanoid.Generate();

        // Store handshake data
        var handshakeData = new LoginHandshakeData
        {
            CodeVerifier = codeVerifier,
            ReturnUrl = returnUrl,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await sessionStore.SetLoginHandshakeAsync(state, handshakeData, ct);

        // Build Auth0 authorization URL
        var redirectUri = LoginCallback.GetRedirectUri(context, linkGenerator);
        var authUrl = BuildAuthorizationUrl(options, redirectUri, state, codeChallenge);

        return TypedResults.Redirect(authUrl);
    }

    private static string BuildAuthorizationUrl(AuthOptions options, string redirectUri, string state, string codeChallenge)
    {
        var queryParams = HttpUtility.ParseQueryString(string.Empty);
        queryParams["client_id"] = options.ClientId;
        queryParams["response_type"] = "code";
        queryParams["scope"] = "openid profile email offline_access";
        queryParams["redirect_uri"] = redirectUri;
        queryParams["state"] = state;
        queryParams["code_challenge"] = codeChallenge;
        queryParams["code_challenge_method"] = "S256";
        queryParams["audience"] = options.Audience;

        return $"{options.AuthorityUrl}/authorize?{queryParams}";
    }
}
