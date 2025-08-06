using Astera.Api.Abstractions;
using Astera.Api.Data;
using Astera.Api.Models.Entities;
using Astera.Shared;
using Microsoft.EntityFrameworkCore;

namespace Astera.Api.Services;

public class AuthZeroUserService(DatabaseContext context) : IAuthZeroUserService
{
    public async Task<AppUser?> FindUserByAuthZeroSubjectAsync(string subjectId, CancellationToken ct = default)
        => await context.Users
            .Include(u => u.Claims)
            .Include(u => u.Roles)!
                .ThenInclude(r => r.Role)
            .FirstOrDefaultAsync(u => u.Claims!.Any(c =>
                c.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId && c.ClaimValue == subjectId), ct);

    public async Task<bool> UserExistsByAuthZeroSubjectAsync(string subjectId, CancellationToken ct = default)
        => await context.UserClaims.AnyAsync(
            c => c.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId && c.ClaimValue == subjectId, ct);

    public async Task<bool> UserExistsByAuthZeroSubjectAsyncBesidesThisUser(
        string subjectId,
        string userId,
        CancellationToken ct = default)
        => await context.UserClaims
            .Where(c => c.UserId != userId)
            .AnyAsync(c => c.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId && c.ClaimValue == subjectId, ct);
}
