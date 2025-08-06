using System.Diagnostics;
using Astera.Api.Abstractions;
using Astera.Api.Extensions;
using Astera.Api.Helpers;
using Astera.Shared;
using Astera.Shared.DTOs.Responses;
using Astera.Shared.Models.Common.ApiResponse;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Astera.Api.Handlers;

public static class GetSelf
{
    private static readonly Action<ILogger, Exception?> LogUnreachableException =
        LoggerMessage.Define(LogLevel.Critical, new EventId(1, "UnreachableException"), "This should never happen");

    public static void MapSelf(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGet($"/api/{GlobalConstants.Routes.ApiVersion}/{GlobalConstants.Routes.Self}", Execute)
            .WithTags("Self")
            .WithName(nameof(GetSelf))
            .WithSummary("Get self profile information.")
            .Produces<ApiResponse<SelfResponse>>()
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .Stable();
    }

    public static async Task<IResult> Execute(
        HttpContext ctx,
        IUserRepository repository,
        ILogger<Program> logger,
        CancellationToken ct = default)
    {
        var userId = ctx.User.GetSubjectId();
        var user = await repository
            .GetUserByIdQueryable(userId, includeRoles: true, includeClaims: true)
            .Where(x => x.IsBanned == false)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);

        return user switch
        {
            null => LogAndReturnUnauthorized(logger),
            { } validUser => TypedResults.Ok(validUser.ToSelfResponse().ToApiResponse())
        };
    }

    private static IResult LogAndReturnUnauthorized(ILogger<Program> logger)
    {
        LogUnreachableException(logger, new UnreachableException());
        return ErrorResults.Unauthorized;
    }
}
