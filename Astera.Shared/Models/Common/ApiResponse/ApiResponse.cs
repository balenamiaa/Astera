using System.Text.Json.Serialization;

namespace Astera.Shared.Models.Common.ApiResponse;

public sealed class ApiResponse<T>(T data) where T : class
{
    [JsonPropertyName("data")]
    public T Data { get; init; } = data;

    [JsonPropertyName("meta")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Dictionary<string, object>? Meta { get; set; }
}

public sealed class ApiListResponse<T>(List<T> data) where T : class
{
    [JsonPropertyName("data")]
    public List<T> Data { get; init; } = data;

    [JsonPropertyName("meta")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Dictionary<string, object>? Meta { get; set; }
}
