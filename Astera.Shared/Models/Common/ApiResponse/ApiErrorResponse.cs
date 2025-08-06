using System.Text.Json.Serialization;

namespace Astera.Shared.Models.Common.ApiResponse;

public sealed record ApiErrorResponse
{
    public ApiErrorResponse()
    {
    }

    public ApiErrorResponse(ApiError error)
    {
        Errors = [error];
    }

    [JsonPropertyName("errors")]
    public ApiError[] Errors { get; init; } = [];

    [JsonPropertyName("meta")]
    public Dictionary<string, object>? Meta { get; set; }
}

public sealed record ApiError
{
    private string? _status;
    private int? _statusCode;

    public string? Status
    {
        get => _status;
        set
        {
            if (value is null)
                return;

            _status = value;
            _statusCode = int.Parse(value);
        }
    }

    [JsonIgnore]
    public int? StatusCode
    {
        get => _statusCode;
        init
        {
            if (value is null)
                return;

            _statusCode = value;
            _status = _statusCode.ToString();
        }
    }

    public string? Code { get; set; }

    public string? Id { get; set; }

    public string? Title { get; set; }

    public string? Detail { get; set; }

    public ApiErrorSource? Source { get; set; }
}

public sealed record ApiErrorSource(string? Pointer = null, string? Parameter = null, string? Header = null);
