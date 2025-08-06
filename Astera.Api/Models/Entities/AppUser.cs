using System.ComponentModel.DataAnnotations;
using Astera.Api.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Astera.Api.Models.Entities;

public sealed class AppUser : IdentityUser, IAuditable
{
    public AppUser()
    {
        Id = Guid.CreateVersion7().ToString();
    }

    /// <summary>
    /// Gets or sets the email address for this user.
    /// </summary>
#pragma warning disable CS8765 // Nullability of type of parameter doesn't match overridden member (possibly because of nullability attributes).
    public override required string Email { get; set; }
#pragma warning restore CS8765 // Nullability of type of parameter doesn't match overridden member (possibly because of nullability attributes).

    /// <summary>
    /// The id of the user that created this resource.
    /// </summary>
    [MaxLength(36)]
    public required string CreatedBy { get; set; }

    /// <summary>
    /// The id of the user that last updated this resource.
    /// </summary>
    [MaxLength(36)]
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Gets or sets the creation date of a user.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the update date of a user's info.
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the ban date of a user.
    /// </summary>
    public DateTimeOffset? BannedAt { get; set; }

    /// <summary>
    /// Gets or sets a flag indicating if a user is banned.
    /// </summary>
    /// <value>True if the user has been banned, otherwise false.</value>
    public bool IsBanned { get; set; }

    #region Navigation

    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public List<AppUserRole>? Roles { get; set; }

    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public List<AppUserClaim>? Claims { get; set; }

    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public List<AppUserLogin>? Logins { get; set; }

    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public List<AppUserToken>? Tokens { get; set; }

    #endregion
}
