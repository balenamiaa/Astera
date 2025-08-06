using System.Security.Claims;
using Astera.Api.Abstractions;
using Astera.Api.Extensions;
using Astera.Api.Helpers;
using Astera.Api.Models.Entities;
using Microsoft.Extensions.Logging;

namespace Astera.Api.Middlewares;

public sealed class OnboardingMiddleware : IMiddleware
{
    private readonly IAuthZeroUserService _userService;
    private readonly ILogger<OnboardingMiddleware> _logger;

    private static readonly Action<ILogger, string, Exception?> LogProcessingUserRequest =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(1, "ProcessingUserRequest"),
            "Processing request for Auth0 user: {SubjectId}");

    private static readonly Action<ILogger, string, Exception?> LogUserNotOnboarded =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(2, "UserNotOnboarded"),
            "User {SubjectId} not found in database, redirecting to onboarding");

    private static readonly Action<ILogger, string, Exception?> LogUserBanned =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(3, "UserBanned"),
            "User {SubjectId} is banned, redirecting to blocked page");

    private static readonly Action<ILogger, string, Exception?> LogUserPassedValidation =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(4, "UserPassedValidation"),
            "User {SubjectId} successfully passed");

    private static readonly Action<ILogger, Exception?> LogOnboardingMiddlewareException =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(5, "OnboardingMiddlewareException"),
            "Error processing Auth0 middleware for user");

    public OnboardingMiddleware(IAuthZeroUserService userService, ILogger<OnboardingMiddleware> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // If user is not authenticated, let the authentication middleware handle it
        if (!context.User.IsAuthenticated())
        {
            await next(context);
            return;
        }

        Console.WriteLine($"User authenticated: {context.User.Identity?.IsAuthenticated}");
        Console.WriteLine($"User claims: {System.Text.Json.JsonSerializer.Serialize(context.User.Claims.Select(c => new { c.Type, c.Value }))}");
        Console.WriteLine($"Request path: {context.Request.Path}");

        try
        {
            // Extract Auth0 subject ID from token
            var subjectId = context.User.GetSubjectId();
            LogProcessingUserRequest(_logger, subjectId, null);

            // Find user in database by Auth0 subject ID
            var user = await _userService.FindUserByAuthZeroSubjectAsync(subjectId);

            if (user == null)
            {
                // User not found in database - redirect client to onboarding page
                LogUserNotOnboarded(_logger, subjectId, null);
                await HandleUserNotOnboarded(context);
                return;
            }

            if (user.IsBanned)
            {
                // User is banned - redirect to client to banned page
                LogUserBanned(_logger, subjectId, null);
                await HandleBannedUser(context);
                return;
            }

            // User is valid and onboarded - add roles and claims to context
            EnrichUserContext(context, user);

            LogUserPassedValidation(_logger, subjectId, null);
        }
        catch (Exception ex)
        {
            LogOnboardingMiddlewareException(_logger, ex);
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("Internal server error");
            return;
        }

        await next(context);
    }

    private static async Task HandleUserNotOnboarded(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ErrorResults.NotOnboarded);
    }

    private static async Task HandleBannedUser(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ErrorResults.Banned);
    }

    private static void EnrichUserContext(HttpContext context, AppUser user)
    {
        // Create a new ClaimsIdentity with the user's information
        if (context.User.Identity is not ClaimsIdentity identity)
            return;

        // Create a new identity
        var newIdentity = new ClaimsIdentity(identity.AuthenticationType);

        // Add our internal user ID as the NameIdentifier
        newIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));
        newIdentity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
        newIdentity.AddClaim(new Claim(ClaimTypes.Name, user.UserName!));
        newIdentity.AddClaim(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber!));

        // Add user's roles
        if (user.Roles != null)
            foreach (var roleName in user.Roles.Select(userRole => userRole.Role!.Name))
                newIdentity.AddClaim(new Claim(ClaimTypes.Role,
                    roleName ?? throw new ArgumentNullException(nameof(roleName))));

        // Add user's claims
        if (user.Claims != null)
            foreach (var userClaim in user.Claims.Where(c => !string.IsNullOrEmpty(c.ClaimType)))
                newIdentity.AddClaim(new Claim(userClaim.ClaimType!,
                    userClaim.ClaimValue ?? throw new ArgumentNullException(nameof(userClaim.ClaimValue))));

        context.User = new ClaimsPrincipal(newIdentity);
    }
}
