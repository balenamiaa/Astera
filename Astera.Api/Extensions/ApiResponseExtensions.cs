using Astera.Shared.Models.Common.ApiResponse;

namespace Astera.Api.Extensions;

public static class ApiResponseExtensions
{
    public static ApiResponse<T> ToApiResponse<T>(this T data) where T : class
        => new(data);

    public static ApiListResponse<T> ToApiListResponse<T>(this List<T> data, ApiOffsetPaginationMeta? pagination = null) where T : class
    {
        var response = new ApiListResponse<T>(data);

        if (pagination is not null)
        {
            response.Meta ??= new();
            response.Meta.Add("pagination", pagination);
        }

        return response;
    }

    public static IResult ToErrorResult(this ApiErrorResponse response)
    {
        var statusCode = response.Errors.FirstOrDefault()?.StatusCode ?? 500;
        return TypedResults.Json(response, JsonSourceGenerationContext.Default.ApiErrorResponse, statusCode: statusCode);
    }
}
