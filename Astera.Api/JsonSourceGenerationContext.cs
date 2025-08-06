using System.Text.Json.Serialization;
using Astera.Shared.DTOs.Requests;
using Astera.Shared.DTOs.Responses;
using Astera.Shared.Models.Common.ApiResponse;

namespace Astera.Api;

[JsonSerializable(typeof(OnboardUserRequest))]


[JsonSerializable(typeof(StatusResponse))]
[JsonSerializable(typeof(SelfResponse))]
[JsonSerializable(typeof(UserResponse))]
[JsonSerializable(typeof(UserRoleResponse))]
[JsonSerializable(typeof(UserClaimResponse))]
[JsonSerializable(typeof(ApiResponse<SelfResponse>))]
[JsonSerializable(typeof(ApiResponse<UserResponse>))]
[JsonSerializable(typeof(ApiListResponse<UserResponse>))]
[JsonSerializable(typeof(ApiErrorResponse))]
[JsonSerializable(typeof(ApiError))]
[JsonSerializable(typeof(ApiErrorSource))]
[JsonSourceGenerationOptions(
    UseStringEnumConverter = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    WriteIndented = false)]
internal partial class JsonSourceGenerationContext : JsonSerializerContext;
