using Astera.Shared;

namespace Astera.Api.Handlers.Users;

public static class Routes
{
    public static void MapUsers(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup($"/api/{GlobalConstants.Routes.ApiVersion}/{GlobalConstants.Routes.UsersGroup}")
            .WithTags("Users");

        OnboardUser.Map(group);
    }
}
