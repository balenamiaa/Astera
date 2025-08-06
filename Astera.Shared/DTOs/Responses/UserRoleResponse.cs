namespace Astera.Shared.DTOs.Responses;

public sealed class UserRoleResponse
{
    public required string Id { get; init; }
    public required string? Name { get; init; }
    public required string? Description { get; init; }
    public required bool Reserved { get; init; }
}
