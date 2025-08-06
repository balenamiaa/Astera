namespace Astera.Shared.DTOs.Responses;

public sealed class StatusResponse
{
    public required string Name { get; init; }

    public required string Version { get; init; }

    public required DateTime StartTime { get; init; }

    public required string Host { get; set; }
}
