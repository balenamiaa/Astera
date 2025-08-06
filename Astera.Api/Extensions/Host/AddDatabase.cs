using Astera.Api.Data;
using Astera.Shared.Models.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
    {
        builder.AddOptions<DatabaseOptions>(DatabaseOptions.SectionName);

        builder.Services
            .AddDbContext<DatabaseContext>((sp, opts) =>
            {
                opts.UseNpgsql(
                    sp.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString,
                    o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
            });

        return builder;
    }
}
