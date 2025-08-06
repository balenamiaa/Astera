namespace Astera.Shared.DTOs.Responses;

public sealed class SelfResponse
{
    public required string Id { get; init; }

    public required string UserName { get; init; }

    public required string Email { get; init; }

    public required string PhoneNumber { get; init; }

    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; init; }

    public List<UserRoleResponse>? Roles { get; init; }

    public List<UserClaimResponse>? Claims { get; init; }
}
