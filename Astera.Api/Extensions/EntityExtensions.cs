using Astera.Api.Models.Entities;
using Astera.Shared.DTOs.Responses;

namespace Astera.Api.Extensions;

/// <summary>
/// Extension methods for converting entities to DTOs.
/// </summary>
public static class EntityExtensions
{
    /// <summary>
    /// Converts an AppUser entity to a SelfResponse DTO.
    /// </summary>
    /// <param name="user">The user entity.</param>
    /// <returns>The self response DTO.</returns>
    public static SelfResponse ToSelfResponse(this AppUser user)
        => new()
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber!,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            Roles = user.Roles?.Select(ToUserRoleResponse).ToList(),
            Claims = user.Claims?.Select(ToUserClaimResponse).ToList(),
        };

    /// <summary>
    /// Converts an AppUser entity to a UserResponse DTO.
    /// </summary>
    /// <param name="user">The user entity.</param>
    /// <returns>The user response DTO.</returns>
    public static UserResponse ToUserResponse(this AppUser user)
        => new()
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email,
            EmailVerified = user.EmailConfirmed,
            PhoneNumber = user.PhoneNumber!,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            BannedAt = user.BannedAt,
            IsBanned = user.IsBanned,
            Roles = user.Roles?.Select(ToUserRoleResponse).ToList(),
            Claims = user.Claims?.Select(ToUserClaimResponse).ToList(),
        };

    private static UserRoleResponse ToUserRoleResponse(AppUserRole userRole)
        => new()
        {
            Id = userRole.RoleId,
            Name = userRole.Role!.Name,
            Description = userRole.Role.Description,
            Reserved = userRole.Role.Reserved,
        };

    private static UserClaimResponse ToUserClaimResponse(AppUserClaim userClaim)
        => new()
        {
            Id = userClaim.Id,
            ClaimType = userClaim.ClaimType,
            Value = userClaim.ClaimValue,
        };
}
