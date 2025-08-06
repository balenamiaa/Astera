using Astera.Api.Abstractions;
using Astera.Api.Middlewares;
using Astera.Api.Services;
using Astera.Shared;
using Microsoft.AspNetCore.Http.Metadata;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    /// <summary>
    /// Adds BFF authentication services.
    /// </summary>
    public static IServiceCollection AddBffAuthentication(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddScoped<IBffSessionStore, BffSessionStore>();
        services.AddScoped<BffAuthenticationMiddleware>();

        services.AddHttpClient(GlobalConstants.BffHttpClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();

            // Accept any certificate in testing environment.
            if (environment.IsEnvironment("Testing"))
            {
                handler.ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            }

            return handler;
        });

        return services;
    }

    /// <summary>
    /// Adds BFF authentication middleware to the pipeline.
    /// Only applies to endpoints that are not tagged with "Auth", as that would cause a recursion.
    /// </summary>
    public static WebApplication UseBffAuthenticationMiddleware(this WebApplication app)
    {
        app.UseWhen(
            ShouldRunBffAuthentication,
            branch => branch.UseMiddleware<BffAuthenticationMiddleware>());
        return app;
    }


    private static bool ShouldRunBffAuthentication(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint is null)
            return false;

        var tags = endpoint.Metadata.GetMetadata<ITagsMetadata>()?.Tags;
        return tags?.Contains("Auth") != true;
    }
}
