using Microsoft.AspNetCore.Diagnostics;

namespace Astera.Api.Helpers.ExceptionHandlers;

public static class UseExceptionHandler
{
    public static void UseExtendedExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(builder => builder.Run(ExceptionHandlerMiddleware));
        return;

        async Task ExceptionHandlerMiddleware(HttpContext context)
        {
            var exception = context.Features.Get<IExceptionHandlerPathFeature>()!.Error;

            // If the exception is a BadHttpRequestException, it's handled by the BadHttpRequestExceptionFilter. (response is already written)
            if (exception is BadHttpRequestException)
            {
                await ExceptionHandlers.BadRequestExceptionFilter(exception, context);
                return;
            }

            // An unknown exception occurred.
            await ExceptionHandlers.UnhandledExceptionFilter(exception, context, app);
        }
    }
}
