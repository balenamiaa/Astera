using Microsoft.AspNetCore.Identity;

namespace Astera.Api.Models.Entities;

public sealed class AppUserRole : IdentityUserRole<string>
{
    /// <summary>
    /// Represents a navigational property.
    /// </summary>
    public AppRole? Role { get; set; }
}
