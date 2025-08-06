using System.ComponentModel.DataAnnotations;

namespace Astera.Shared.Models.Options;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    [Required]
    public required string ConnectionString { get; set; }
}
