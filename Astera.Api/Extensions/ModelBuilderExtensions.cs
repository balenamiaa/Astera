using Astera.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Astera.Api.Extensions;

public static class ModelBuilderExtensions
{
    public static ModelBuilder AddExtendedIdentitySchema(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(user =>
        {
            // The relationships between User and other entity types:
            // Each User can have many UserClaims
            user.HasMany(u => u.Claims).WithOne().HasForeignKey(uc => uc.UserId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            // Each User can have many UserLogins
            user.HasMany(u => u.Logins).WithOne().HasForeignKey(ul => ul.UserId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            // Each User can have many UserTokens
            user.HasMany(u => u.Tokens).WithOne().HasForeignKey(ut => ut.UserId).IsRequired();

            // Each User can have many entries in the UserRole join table
            user.HasMany(u => u.Roles).WithOne().HasForeignKey(ur => ur.UserId).IsRequired();
        });

        modelBuilder.Entity<AppRole>(role =>
        {
            // Limit the size of columns to use efficient database types
            role.Property(r => r.Description).HasMaxLength(256);

            // The relationships between Role and other entity types:
            // Each Role can have many entries in the UserRole join table
            role.HasMany(r => r.Users).WithOne(ur => ur.Role).HasForeignKey(ur => ur.RoleId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            // Each Role can have many associated RoleClaims
            role.HasMany(r => r.Claims).WithOne().HasForeignKey(rc => rc.RoleId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        });

        return modelBuilder;
    }
}
