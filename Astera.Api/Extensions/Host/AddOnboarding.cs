using Astera.Api.Middlewares;
using Microsoft.AspNetCore.Authorization;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    /// <summary>
    /// Adds onboarding services.
    /// </summary>
    public static IServiceCollection AddOnboarding(this IServiceCollection services)
    {
        services.AddScoped<OnboardingMiddleware>();
        return services;
    }

    public static WebApplication UseOnboardingMiddleware(this WebApplication app)
    {
        app.UseWhen(
            ShouldRunOnboarding,
            branch => branch.UseMiddleware<OnboardingMiddleware>());
        return app;
    }

    private static bool ShouldRunOnboarding(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint is null)
            return false;

        // Skip if anonymous endpoint
        if (endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null ||
            endpoint.Metadata.GetMetadata<AllowAnonymousAttribute>() is not null)
            return false;

        // Skip onboarding endpoint itself
        var name = endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName;
        return !string.Equals(name, nameof(Astera.Api.Handlers.Users.OnboardUser), StringComparison.Ordinal);
    }
}
