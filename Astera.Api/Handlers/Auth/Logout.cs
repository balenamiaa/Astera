using System.Web;
using Astera.Api.Abstractions;
using Astera.Shared;
using Astera.Shared.Models.Options;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

namespace Astera.Api.Handlers.Auth;

public static class Logout
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGet(GlobalConstants.Routes.BffLogout, Execute)
            .WithName(nameof(Logout))
            .WithSummary("Logs out the current user and clears session.")
            .WithDescription("Clears the user's session from Redis and removes the session cookie. Optionally redirects to Auth0 logout.")
            .Produces(StatusCodes.Status302Found)
            .AllowAnonymous()
            .Stable();
    }

    public static async Task<IResult> Execute(
        IBffSessionStore sessionStore,
        IOptions<AuthOptions> authOptions,
        HttpContext context,
        string? returnUrl = null,
        bool logoutFromAuth0 = false,
        CancellationToken ct = default)
    {
        returnUrl ??= "/";

        if (context.Request.Cookies.TryGetValue(GlobalConstants.SessionIdCookieName, out var sessionId) &&
            !string.IsNullOrEmpty(sessionId))
        {
            await sessionStore.RemoveSessionAsync(sessionId, ct);
        }

        context.Response.Cookies.Delete(GlobalConstants.SessionIdCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        });

        // Optional?
        if (logoutFromAuth0)
        {
            var options = authOptions.Value;
            var logoutUrl = BuildAuth0LogoutUrl(options, context, returnUrl);
            return TypedResults.Redirect(logoutUrl);
        }

        return TypedResults.Redirect(returnUrl);
    }

    private static string BuildAuth0LogoutUrl(AuthOptions options, HttpContext context, string returnUrl)
    {
        var scheme = context.Request.Scheme;
        var host = context.Request.Host;
        var logoutReturnUri = $"{scheme}://{host}{returnUrl}";

        var queryParams = HttpUtility.ParseQueryString(string.Empty);
        queryParams["client_id"] = options.ClientId;
        queryParams["returnTo"] = logoutReturnUri;

        return $"{options.AuthorityUrl}/v2/logout?{queryParams}";
    }
}
