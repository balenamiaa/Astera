using Astera.Shared;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Astera.Api.Extensions.Host;

public static class OTELExtensions
{
    public static WebApplicationBuilder AddOTEL(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(GlobalConstants.AppName))
            .WithTracing(tracing => tracing
                .AddHttpClientInstrumentation()
                .AddAspNetCoreInstrumentation())
            .UseOtlpExporter();

        return builder;
    }
}
