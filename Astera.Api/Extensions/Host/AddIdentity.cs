using Astera.Api.Data;
using Astera.Api.Models.Entities;
using NanoidDotNet;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static IServiceCollection AddIdentity(this IServiceCollection services)
    {
        services.AddIdentityCore<AppUser>(opts =>
            {
                // User settings.
                opts.User.RequireUniqueEmail = true;
                opts.User.AllowedUserNameCharacters = Nanoid.Alphabets.Letters;
            })
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<DatabaseContext>();

        return services;
    }
}
