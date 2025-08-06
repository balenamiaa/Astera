using Microsoft.AspNetCore.Identity;

namespace Astera.Api.Models.Entities;

public sealed class AppRole : IdentityRole<string>
{
    public AppRole()
    {
        Id = Guid.CreateVersion7().ToString();
    }

    /// <summary>
    /// Gets or sets the description for this role.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets a flag indicating if a role can be edited.
    /// </summary>
    /// <value>True if the role has been seeded as reserved, otherwise false.</value>
    public bool Reserved { get; init; }

    #region Navigation

    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public List<AppUserRole>? Users { get; set; }

    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public List<AppRoleClaim>? Claims { get; set; }

    #endregion
}
