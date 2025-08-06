using System.Diagnostics;
using Astera.Shared;
using Astera.Shared.DTOs.Responses;
using Scalar.AspNetCore;

namespace Astera.Api.Handlers;

public static class GetStatus
{
    public static void MapStatus(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGet($"/api/{GlobalConstants.Routes.ApiVersion}/{GlobalConstants.Routes.Status}", Execute)
            .WithTags("Status")
            .WithName(nameof(GetStatus))
            .WithSummary("Get status of the system.")
            .Produces<StatusResponse>()
            .AllowAnonymous()
            .Stable();
    }

    private static readonly StatusResponse StatusResponse = new()
    {
        Name = GlobalConstants.AppName,
        Host = Environment.MachineName,
        Version = typeof(Program).Assembly.GetName().Version!.ToString(3),
        StartTime = Process.GetCurrentProcess().StartTime,
    };

    public static StatusResponse Execute() => StatusResponse;
}
