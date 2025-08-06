using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static IServiceCollection AddJsonConfig(this IServiceCollection services)
    {
        services.ConfigureOptions<ConfigureJsonOptions>();
        return services;
    }

    private sealed class ConfigureJsonOptions : IConfigureOptions<JsonOptions>
    {
        public void Configure(JsonOptions options)
        {
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.SerializerOptions.TypeInfoResolver = JsonSourceGenerationContext.Default;
            options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        }
    }
}
