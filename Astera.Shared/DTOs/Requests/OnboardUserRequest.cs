namespace Astera.Shared.DTOs.Requests;

public sealed class OnboardUserRequest
{
    public required string UserName { get; set; }
    public required string PhoneNumber { get; set; }
}
