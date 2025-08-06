using Astera.Shared.Models.Options;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;
using Astera.Shared;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static WebApplicationBuilder AddCache(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<RedisOptions>(builder.Configuration.GetSection(RedisOptions.SectionName));

        builder.Services.AddStackExchangeRedisCache(options =>
        {
            var redisConnectionString = builder.GetOption<RedisOptions>(RedisOptions.SectionName).ConnectionString;
            options.Configuration = redisConnectionString;
            options.InstanceName = $"{GlobalConstants.AppName}_";
        });

        builder.Services.AddFusionCache()
            .WithSerializer(new FusionCacheSystemTextJsonSerializer());

        return builder;
    }
}
