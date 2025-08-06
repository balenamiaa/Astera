using Astera.Api.Abstractions;
using Astera.Api.Extensions;
using Astera.Api.Helpers;
using Astera.Api.Models.Entities;
using Astera.Shared;
using Astera.Shared.DTOs.Requests;
using Astera.Shared.DTOs.Responses;
using Astera.Shared.Models.Common.ApiResponse;
using FluentValidation;
using Scalar.AspNetCore;
using System.Security.Claims;

namespace Astera.Api.Handlers.Users;

public static class OnboardUser
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapPost(GlobalConstants.Routes.OnboardUser, Execute)
            .WithName(nameof(OnboardUser))
            .WithSummary("Onboards new users.")
            .Produces(StatusCodes.Status403Forbidden)
            .Produces<ApiResponse<UserResponse>>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)
            .ValidateRequest()
            .Stable();
    }

    public static async Task<IResult> Execute(
        OnboardUserRequest request,
        IUserRepository repository,
        IAuthZeroUserService authZeroService,
        HttpContext context,
        LinkGenerator linkGenerator,
        CancellationToken ct = default)
    {
        // Extract Auth0 subject ID from the authenticated user
        var subjectId = context.User.GetSubjectId();

        // Check if user is already onboarded by looking for existing user with this auth0 id.
        if (await authZeroService.UserExistsByAuthZeroSubjectAsync(subjectId, ct))
            return TypedResults.Forbid();

        // Check for username uniqueness
        var existingUser = await repository.FindByUsernameAsync(request.UserName);
        if (existingUser is not null)
            return ErrorResults.UsernameUniquenessViolation(request.UserName);

        // Extract Auth0 email from the authenticated user
        var email = context.User.FindFirstValue(ClaimTypes.Email) switch
        {
            { } emailValue => emailValue,
            null => throw new InvalidOperationException("Email not found in Auth0 token")
        };

        var user = new AppUser
        {
            UserName = request.UserName,
            Email = email,
            EmailConfirmed = true,
            PhoneNumber = request.PhoneNumber, // TODO: Confirm phone number before onboarding.
            PhoneNumberConfirmed = true,
            CreatedBy = subjectId,
            Claims =
            [
                new AppUserClaim
                {
                    // Add Auth0 subject ID as a claim to link the accounts
                    ClaimType = GlobalConstants.ClaimTypes.AuthZeroId,
                    ClaimValue = subjectId,
                }
            ]
        };

        var result = await repository.CreateAsync(user);

        var selfUri = linkGenerator.GetUriByName(context, nameof(GetSelf)) ?? throw new InvalidOperationException("Failed to generate self URI");

        return result switch
        {
            { Succeeded: true } => TypedResults.Created(selfUri, user.ToUserResponse().ToApiResponse()),
            { Succeeded: false } => new ApiErrorResponse
            {
                Errors = [.. result.Errors.Select(error => new ApiError
                {
                    Title = error.Code,
                    Detail = error.Description,
                    StatusCode = StatusCodes.Status422UnprocessableEntity,
                })],
            }.ToErrorResult()
        };
    }
}
