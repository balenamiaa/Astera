using System.Text.Json;
using Astera.Shared.Models.Common.ApiResponse;

namespace Astera.Api.Helpers.ExceptionHandlers;

public static partial class ExceptionHandlers
{
    // Intercepts all malformed request problems that prevent correct server processing.
    public static async Task BadRequestExceptionFilter(Exception exception, HttpContext context)
    {
        var errorType = GetErrorType(exception);

        if (!errorType.HasValue)
        {
            await SetGenericBadRequestResponse(exception, context);
            return;
        }

        var errorMessage = GetErrorMessage(exception, errorType.Value);

        var error = new ApiErrorResponse
        {
            Errors =
            [
                new ApiError
                {
                    Title = "Validation Error.",
                    Detail = string.Format(errorMessage.MessageKey, errorMessage.Parameter, errorMessage.Value ?? string.Empty),
                    Source = new ApiErrorSource { Parameter = errorMessage.Parameter },
                },
            ],
        };

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(error);
    }

    private static ErrorType? GetErrorType(Exception exception)
    {
        if (exception.Message.Contains("Failed to bind parameter"))
            return ErrorType.parameter_binding_error;

        if (exception.Message.Contains("Required parameter"))
            return ErrorType.query_parameter_required_error;

        if (exception.InnerException is JsonException)
        {
            if (exception.InnerException.Message.Contains("The JSON value could not be converted"))
                return ErrorType.json_serialization_error;

            if (exception.InnerException.Message.Contains("missing required properties"))
                return ErrorType.body_parameter_required_error;
        }

        return null;
    }

    private static ErrorMessage GetErrorMessage(Exception exception, ErrorType errorType)
    {
        var jsonException = exception.InnerException as JsonException;

        switch (errorType)
        {
            case ErrorType.query_parameter_required_error:
                return new ErrorMessage(
                    Parameter: exception.Message.Split("\"")[1].Split(' ')[1],
                    MessageKey: "Required parameter '{0}' was not provided from query string.");

            case ErrorType.parameter_binding_error:
                var elements = exception.Message.Split("\"");
                return new ErrorMessage(
                    Parameter: elements[1].Split(' ')[1],
                    MessageKey: "Failed to bind parameter '{0}' from '{1}'.",
                    Value: elements[3]);

            case ErrorType.body_parameter_required_error:
                var parameters = exception.InnerException!.Message
                    .Split(":").Last().Split(",").Select(x => x.Trim());
                return new ErrorMessage(
                    Parameter: string.Join(", ", parameters),
                    MessageKey: "Required parameter(s) '{0}' was not provided from body.");

            case ErrorType.json_serialization_error:
                return new ErrorMessage(
                    Parameter: jsonException?.Path?[2..] ?? "JSON",
                    MessageKey: "JSON value '{0}' could not be converted.");

            default:
                throw new ArgumentOutOfRangeException(nameof(errorType), errorType, null);
        }
    }

    private static Task SetGenericBadRequestResponse(Exception exception, HttpContext context)
    {
        var badRequestError = new ApiErrorResponse
        {
            Errors =
            [
                new ApiError
                {
                    Title = "BadRequest",
                    Detail = exception.Message,
                },
            ],
        };

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return context.Response.WriteAsJsonAsync(badRequestError);
    }
}

internal sealed record ErrorMessage(in string Parameter, in string MessageKey, in string? Value = null);

internal enum ErrorType
{
    parameter_binding_error,
    json_serialization_error,
    body_parameter_required_error,
    query_parameter_required_error,
}
