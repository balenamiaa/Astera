using Astera.Shared;

namespace Astera.Api.Handlers.Auth;

public static class Routes
{
    public static void MapAuth(this IEndpointRouteBuilder endpoints)
    {
        var bffGroup = endpoints
            .MapGroup(GlobalConstants.Routes.BffAuthGroup)
            .WithTags("Auth");

        Login.Map(bffGroup);
        LoginCallback.Map(bffGroup);
        Logout.Map(bffGroup);
    }
}
