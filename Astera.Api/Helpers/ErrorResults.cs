using Astera.Api.Extensions;
using Astera.Shared.Models.Common.ApiResponse;

namespace Astera.Api.Helpers;

public static class ErrorResults
{
    public static readonly IResult Unauthorized = new ApiErrorResponse
    {
        Errors =
        [
            new ApiError
            {
                Title = "Unauthorized",
                Detail = "You are not authorized to access the requested resource.",
                StatusCode = StatusCodes.Status401Unauthorized,
            },
        ],
    }.ToErrorResult();

    public static IResult UsernameUniquenessViolation(string username)
    {
        return new ApiErrorResponse
        {
            Errors =
            [
                new ApiError
                {
                    Title = "Uniqueness Violation",
                    Detail = $"Username '{username}' is already taken.",
                    StatusCode = StatusCodes.Status422UnprocessableEntity,
                },
            ],
        }.ToErrorResult();
    }

    // Api Error Responses
    public static readonly ApiErrorResponse NotOnboarded = new()
    {
        Errors =
        [
            new ApiError
            {
                Code = "NotOnboarded",
                StatusCode = StatusCodes.Status403Forbidden,
            },
        ],
    };

    public static readonly ApiErrorResponse Banned = new()
    {
        Errors =
        [
            new ApiError
            {
                Code = "Banned",
                StatusCode = StatusCodes.Status403Forbidden,
            },
        ],
    };
}
