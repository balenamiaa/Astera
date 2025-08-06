using Astera.Api.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace Astera.Api.Abstractions;

/// <summary>
/// Note: User Store AutoSaveChanges is enabled
/// </summary>
public interface IUserRepository
{
    IQueryable<AppUser> GetUsersQueryable();

    IQueryable<AppUser> GetUserByIdQueryable(
        string id,
        bool includeRoles = false,
        bool includeClaims = false,
        bool includeLogins = false,
        bool includeTokens = false);

    IQueryable<AppUser> GetUsersByIdsQueryable(string[] ids);

    Task<IdentityResult> CreateAsync(AppUser user);

    Task<IdentityResult> UpdateAsync(AppUser user);

    Task<IdentityResult> DeleteAsync(AppUser user);

    Task<AppUser?> FindByEmailAsync(string email);

    Task<AppUser?> FindByUsernameAsync(string username);

    string NormalizeName(string name);

    string NormalizeEmail(string email);
}
