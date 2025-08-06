using Astera.Shared.Models.Common.ApiResponse;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Astera.Api.Helpers.ExceptionHandlers;

public static partial class ExceptionHandlers
{
    private static readonly Action<ILogger, Exception?> LogUnhandledException =
        LoggerMessage.Define(
            LogLevel.Critical,
            new EventId(1, "UnhandledException"),
            "An unhandled exception occured");

    // Intercepts any problems left unresolved by the program's code.
    public static Task UnhandledExceptionFilter(Exception exception, HttpContext context, WebApplication app)
    {
        LogUnhandledException(app.Logger, exception);

        var error = new ApiErrorResponse
        {
            Errors =
            [
                new ApiError
                {
                    Title = "An unhandled exception occured.",
                    Detail = exception.Message,
                    StatusCode = StatusCodes.Status500InternalServerError,
                },
            ],
        };

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return context.Response.WriteAsJsonAsync(error);
    }

    public static void Configure(WebApplication app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                LogUnhandledException(app.Logger, exception);

                var error = new ApiErrorResponse
                {
                    Errors =
                    [
                        new ApiError
                        {
                            Title = "An unhandled exception occured.",
                            Detail = exception?.Message,
                            StatusCode = StatusCodes.Status500InternalServerError,
                        },
                    ],
                };

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(error);
            });
        });
    }
}
