using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Astera.Client.Options;

/// <summary>
/// Configuration options for the Astera API client.
/// </summary>
public sealed class AsteraClientOptions
{
    public const string SectionName = "AsteraClient";

    /// <summary>
    /// The base address of the Astera API.
    /// </summary>
    [Required]
    [Url]
    public required Uri BaseAddress { get; set; }

    /// <summary>
    /// The timeout for HTTP requests. Default is 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Optional JSON serializer options for customization.
    /// </summary>
    public JsonSerializerOptions? JsonOptions { get; set; }

    /// <summary>
    /// Whether to enable session-based authentication (BFF pattern).
    /// When true, cookies will be handled automatically for session management.
    /// </summary>
    public bool EnableSessionAuthentication { get; set; } = true;

    /// <summary>
    /// Gets the (<see cref="SectionName"/>) configuration section for the Astera client.
    /// </summary>
    /// <param name="configuration">The configuration to get the section from.</param>
    /// <returns>The (<see cref="SectionName"/>) configuration section.</returns>
    public static IConfigurationSection GetConfigurationSection(IConfiguration configuration)
    {
        return configuration.GetSection(SectionName);
    }
}
