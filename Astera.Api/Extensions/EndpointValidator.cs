using System.Diagnostics;
using Astera.Shared.Models.Common.ApiResponse;
using FluentValidation;
using FluentValidation.Results;

namespace Astera.Api.Extensions;


public static class EndpointValidator
{
    public static TBuilder ValidateRequest<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.AddEndpointFilterFactory((ctx, next) =>
        {
            var descriptors = ctx.MethodInfo.GetParameters().Select((p, idx) => new
            {
                p.ParameterType,
                Index = idx,
                ValidatorType = typeof(IValidator<>).MakeGenericType(p.ParameterType)
            });

            return async invocation =>
            {
                var sp = invocation.HttpContext.RequestServices;

                foreach (var d in descriptors)
                {
                    if (sp.GetService(d.ValidatorType) is not IValidator validator)
                        continue;

                    var arg = invocation.Arguments[d.Index];
                    var result = await validator.ValidateAsync(
                        new ValidationContext<object>(arg!));

                    if (!result.IsValid)
                        return FailedValidationResult(result);
                }

                return await next(invocation);
            };
        });
    }

    private static IResult FailedValidationResult(ValidationResult validationResult)
    {
        return new ApiErrorResponse
        {
            // Note: error.PropertyName may hold an inconsistent value that does not match the value of PropertyName in the FormattedMessagePlaceholderValues dictionary.
            // Note: You can provide a custom property name in your validations by using the WithName() method.
            Errors = [.. validationResult.Errors.Select(error => new ApiError
            {
                Title = error.ErrorCode,
                Detail = error.ErrorMessage,
                Source = new ApiErrorSource { Parameter = error.FormattedMessagePlaceholderValues["PropertyName"].ToString() },
                StatusCode = StatusCodes.Status400BadRequest,
            })],
        }.ToErrorResult();
    }
}
