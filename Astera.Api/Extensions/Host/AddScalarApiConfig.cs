using Astera.Api.Helpers.OpenApi;
using Astera.Shared;
using Scalar.AspNetCore;

namespace Astera.Api.Extensions.Host;

public static class ScalarApiConfigExtensions
{
    public static WebApplicationBuilder AddScalarApiConfig(this WebApplicationBuilder builder)
    {
        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.TypeInfoResolverChain.Insert(0, JsonSourceGenerationContext.Default);
        });

        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        return builder;
    }

    public static WebApplication UseScalarApiConfig(this WebApplication app)
    {
        app.MapOpenApi().AllowAnonymous();
        app.MapScalarApiReference(options =>
        {
            options
                .WithTitle(GlobalConstants.AppName)
                .WithTheme(ScalarTheme.BluePlanet)
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
        }).AllowAnonymous();

        return app;
    }
}
