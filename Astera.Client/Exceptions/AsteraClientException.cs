using System.Net;
using Astera.Shared.Models.Common.ApiResponse;

namespace Astera.Client.Exceptions;

/// <summary>
/// Exception thrown when the Astera API returns an error response.
/// </summary>
public sealed class AsteraClientException : Exception
{
    /// <summary>
    /// The HTTP status code of the error response.
    /// </summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// The structured error response from the API, if available.
    /// </summary>
    public ApiErrorResponse? ErrorResponse { get; }

    /// <summary>
    /// The raw response content for debugging purposes.
    /// </summary>
    public string? RawContent { get; }

    public AsteraClientException(
        HttpStatusCode statusCode,
        string message,
        ApiErrorResponse? errorResponse = null,
        string? rawContent = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorResponse = errorResponse;
        RawContent = rawContent;
    }

    public AsteraClientException(
        HttpStatusCode statusCode,
        ApiErrorResponse errorResponse,
        string? rawContent = null)
        : base(GetMessageFromErrorResponse(errorResponse))
    {
        StatusCode = statusCode;
        ErrorResponse = errorResponse;
        RawContent = rawContent;
    }

    private static string GetMessageFromErrorResponse(ApiErrorResponse errorResponse)
        => errorResponse switch
        {
            { Errors: [{ Detail: { } detail }, ..] } => detail,
            { Errors: [{ Title: { } title }, ..] } => title,
            _ => "An error occurred"
        };
}
