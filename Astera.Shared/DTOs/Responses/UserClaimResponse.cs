namespace Astera.Shared.DTOs.Responses;

public sealed class UserClaimResponse
{
    public required int Id { get; init; }
    public required string? ClaimType { get; init; }
    public required string? Value { get; init; }
}
