using Microsoft.AspNetCore.Authorization;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static IServiceCollection AddAuthorizationConfig(this IServiceCollection services)
    {
        services.AddAuthorization()
            .AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAssertion(context =>
                {
                    if (context.Resource is not HttpContext httpCtx)
                        return context.User.IsAuthenticated();

                    // Require authentication for /api/* paths only
                    return !httpCtx.Request.Path.StartsWithSegments("/api") ||
                           context.User.IsAuthenticated();
                })
                .Build());

        return services;
    }
}
