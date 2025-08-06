using Astera.Api.Helpers.OpenApi;
using Scalar.AspNetCore;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static IServiceCollection AddOpenApiConfig(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddScalarTransformers();
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        return services;
    }
}
