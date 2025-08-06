using Astera.Api.Models.Entities;
using Bogus;
using Microsoft.AspNetCore.Identity;

namespace Astera.Tests.Integration.Fakers;

public sealed class UserFaker : Faker<AppUser>
{
    public UserFaker(IdentityOptions identityOptions, bool isBanned = false)
    {
        // Set to default value
        RuleFor(user => user.UpdatedBy, _ => null);
        RuleFor(user => user.UpdatedAt, _ => null);
        RuleFor(user => user.BannedAt, _ => null);
        RuleFor(user => user.Roles, _ => null);
        RuleFor(user => user.Logins, _ => null);
        RuleFor(user => user.Tokens, _ => null);
        RuleFor(user => user.LockoutEnd, _ => null);
        RuleFor(user => user.AccessFailedCount, _ => 0);
        RuleFor(user => user.CreatedAt, _ => default);

        // Set to custom value
        RuleFor(user => user.IsBanned, _ => isBanned);
        RuleFor(user => user.CreatedBy, _ => "test");
        RuleFor(user => user.Email, f => f.Internet.ExampleEmail());
        RuleFor(user => user.NormalizedEmail, (_, u) => u.Email.ToUpperInvariant());
        RuleFor(req => req.UserName, f => f.Random.String2(3, 25, identityOptions.User.AllowedUserNameCharacters));
        RuleFor(req => req.NormalizedUserName, (_, u) => u.UserName!.ToUpperInvariant());
        RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber());
        RuleFor(user => user.Claims, f =>
        [
            new AppUserClaim
            {
                ClaimType = GlobalConstants.ClaimTypes.AuthZeroId,
                ClaimValue = f.Random.Guid().ToString()
            }
        ]);
    }
}
