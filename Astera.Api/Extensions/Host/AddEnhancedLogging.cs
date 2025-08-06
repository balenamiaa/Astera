using Serilog;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static WebApplicationBuilder AddEnhancedLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((ctx, lc) => lc
            .ReadFrom.Configuration(ctx.Configuration)
            .WriteTo.Console()
            .Enrich.FromLogContext());

        return builder;
    }
}
