using Astera.Api.Abstractions;
using Astera.Api.Repositories;
using Astera.Api.Services;

namespace Astera.Api.Extensions.Host;

public static partial class HostExtensions
{
    public static IServiceCollection AddDependencies(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthZeroUserService, AuthZeroUserService>();

        return services;
    }
}
