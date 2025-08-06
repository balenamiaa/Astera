using Astera.Api.Abstractions;
using Astera.Api.Data;
using Astera.Api.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Astera.Api.Repositories;

public sealed class UserRepository(DatabaseContext dbContext, UserManager<AppUser> userManager) : IUserRepository
{
    public IQueryable<AppUser> GetUsersQueryable()
    {
        return dbContext.Users
            .AsNoTracking()
            .AsSplitQuery();
    }

    public IQueryable<AppUser> GetUserByIdQueryable(
        string id,
        bool includeRoles = false,
        bool includeClaims = false,
        bool includeLogins = false,
        bool includeTokens = false)
    {
        var query = dbContext.Users
            .Where(x => x.Id == id)
            .AsSplitQuery();

        if (includeRoles)
            query = query
                .Include(x => x.Roles)!
                .ThenInclude(y => y.Role);

        if (includeClaims)
            query = query.Include(x => x.Claims);

        if (includeLogins)
            query = query.Include(x => x.Logins);

        if (includeTokens)
            query = query.Include(x => x.Tokens);

        return query;
    }

    public IQueryable<AppUser> GetUsersByIdsQueryable(string[] ids)
    {
        return dbContext.Users
            .Where(x => ids.Contains(x.Id))
            .AsSplitQuery();
    }

    public Task<IdentityResult> CreateAsync(AppUser user)
    {
        return userManager.CreateAsync(user);
    }

    public Task<IdentityResult> UpdateAsync(AppUser user)
    {
        return userManager.UpdateAsync(user);
    }

    public Task<IdentityResult> DeleteAsync(AppUser user)
    {
        return userManager.DeleteAsync(user);
    }

    public Task<AppUser?> FindByEmailAsync(string email)
    {
        return userManager.FindByEmailAsync(email);
    }

    public Task<AppUser?> FindByUsernameAsync(string username)
    {
        return userManager.FindByNameAsync(username);
    }

    public string NormalizeName(string name)
    {
        return userManager.NormalizeName(name);
    }

    public string NormalizeEmail(string email)
    {
        return userManager.NormalizeEmail(email);
    }
}
