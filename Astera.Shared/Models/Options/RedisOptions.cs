using System.ComponentModel.DataAnnotations;

namespace Astera.Shared.Models.Options;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public TimeSpan DefaultCacheDuration { get; init; } = TimeSpan.FromHours(1);

    [Required]
    public required string ConnectionString { get; init; }
}
