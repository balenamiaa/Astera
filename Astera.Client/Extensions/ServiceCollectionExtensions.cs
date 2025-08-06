using Astera.Client.Abstractions;
using Astera.Client.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Astera.Client.Extensions;

/// <summary>
/// Extension methods for configuring the Astera client in the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the Astera API client to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Action to configure the client options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAsteraClient(
        this IServiceCollection services,
        Action<AsteraClientOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        // Validate options on startup
        services.AddSingleton<IValidateOptions<AsteraClientOptions>, ValidateAsteraClientOptions>();

        // Register typed HttpClient with cookie container for session support
        services.AddHttpClient<IAsteraClient, AsteraClient>((serviceProvider, httpClient) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<AsteraClientOptions>>().Value;
            httpClient.BaseAddress = options.BaseAddress;
            httpClient.Timeout = options.Timeout;
        })
        .ConfigurePrimaryHttpMessageHandler(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<AsteraClientOptions>>().Value;
            var handler = new HttpClientHandler();

            if (options.EnableSessionAuthentication)
            {
                handler.CookieContainer = new System.Net.CookieContainer();
                handler.UseCookies = true;
            }

            return handler;
        });

        return services;
    }

    /// <summary>
    /// Adds the Astera API client to the service collection with configuration from IConfiguration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configurationSection">The configuration section containing client options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAsteraClient(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfigurationSection configurationSection)
    {
        services.Configure<AsteraClientOptions>(configurationSection);

        // Validate options on startup
        services.AddSingleton<IValidateOptions<AsteraClientOptions>, ValidateAsteraClientOptions>();

        // Register typed HttpClient with cookie container for session support
        services.AddHttpClient<IAsteraClient, AsteraClient>((serviceProvider, httpClient) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<AsteraClientOptions>>().Value;
            httpClient.BaseAddress = options.BaseAddress;
            httpClient.Timeout = options.Timeout;
        })
        .ConfigurePrimaryHttpMessageHandler(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<AsteraClientOptions>>().Value;
            var handler = new HttpClientHandler();

            if (options.EnableSessionAuthentication)
            {
                handler.CookieContainer = new System.Net.CookieContainer();
                handler.UseCookies = true;
            }

            return handler;
        });

        return services;
    }
}

/// <summary>
/// Validates the AsteraClientOptions configuration.
/// </summary>
internal sealed class ValidateAsteraClientOptions : IValidateOptions<AsteraClientOptions>
{
    public ValidateOptionsResult Validate(string? name, AsteraClientOptions options)
    {
        var failures = GetValidationFailures(options).ToList();

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }

    private static IEnumerable<string> GetValidationFailures(AsteraClientOptions options)
    {
        var baseAddressFailure = options.BaseAddress switch
        {
            null => "BaseAddress is required",
            { IsAbsoluteUri: false } => "BaseAddress must be an absolute URI",
            _ => null
        };

        if (baseAddressFailure is not null)
            yield return baseAddressFailure;

        if (options.Timeout <= TimeSpan.Zero)
            yield return "Timeout must be greater than zero";
    }
}
