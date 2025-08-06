namespace Astera.Api.Abstractions;

/// <summary>
/// Represents an auditable resource.
/// </summary>
public interface IAuditable
{
    /// <summary>
    /// The id of the user that created this resource.
    /// </summary>
    string CreatedBy { get; set; }

    /// <summary>
    /// The id of the user that last updated this resource.
    /// </summary>
    string? UpdatedBy { get; set; }

    /// <summary>
    /// Resource creation date.
    /// </summary>
    DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Last resource update date.
    /// </summary>
    DateTimeOffset? UpdatedAt { get; set; }
}
