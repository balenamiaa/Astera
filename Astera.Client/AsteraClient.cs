using System.Net.Http.Json;
using System.Text.Json;
using Astera.Client.Abstractions;
using Astera.Client.Exceptions;
using Astera.Client.Options;
using Astera.Shared;
using Astera.Shared.DTOs.Requests;
using Astera.Shared.DTOs.Responses;
using Astera.Shared.Models.Common.ApiResponse;
using Microsoft.Extensions.Options;

namespace Astera.Client;

/// <summary>
/// HTTP client for the Astera API.
/// </summary>
public sealed class AsteraClient : IAsteraClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public AsteraClient(
        HttpClient httpClient,
        IOptions<AsteraClientOptions> options)
    {
        _httpClient = httpClient;

        var clientOptions = options.Value;
        _httpClient.BaseAddress = clientOptions.BaseAddress;
        _httpClient.Timeout = clientOptions.Timeout;

        _jsonOptions = clientOptions.JsonOptions ?? new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        // Ensure cookie container is enabled for session management
        if (_httpClient.DefaultRequestHeaders.Connection is { } connection &&
            !connection.Contains("Keep-Alive"))
        {
            connection.Add("Keep-Alive");
        }
    }

    /// <inheritdoc />
    public async Task<StatusResponse> GetStatusAsync(CancellationToken ct = default)
        => await GetAsync<StatusResponse>(GlobalConstants.Routes.StatusFullPath, ct);

    /// <inheritdoc />
    public async Task LoginAsync(string? returnUrl = null, CancellationToken ct = default)
    {
        var url = GlobalConstants.Routes.BffLoginFullPath;
        if (!string.IsNullOrEmpty(returnUrl))
        {
            url += $"?returnUrl={Uri.EscapeDataString(returnUrl)}";
        }

        // This will follow redirects and set session cookie automatically
        using var response = await _httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc />
    public async Task LogoutAsync(bool logoutFromAuth0 = false, string? returnUrl = null, CancellationToken ct = default)
    {
        var url = GlobalConstants.Routes.BffLogoutFullPath;
        var queryParams = new List<string>();

        if (logoutFromAuth0)
            queryParams.Add("logoutFromAuth0=true");

        if (!string.IsNullOrEmpty(returnUrl))
            queryParams.Add($"returnUrl={Uri.EscapeDataString(returnUrl)}");

        if (queryParams.Count > 0)
            url += "?" + string.Join("&", queryParams);

        using var response = await _httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc />
    public async Task<ApiResponse<SelfResponse>> GetSelfAsync(CancellationToken ct = default)
        => await GetAsync<ApiResponse<SelfResponse>>(GlobalConstants.Routes.SelfFullPath, ct);

    /// <inheritdoc />
    public async Task<ApiResponse<UserResponse>> OnboardUserAsync(
        OnboardUserRequest request,
        CancellationToken ct = default)
        => await PostJsonAsync<OnboardUserRequest, ApiResponse<UserResponse>>(
            GlobalConstants.Routes.OnboardUserFullPath, request, ct);

    private async ValueTask<T> GetAsync<T>(string uri, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);

        using var response = await _httpClient.SendAsync(request, ct);
        return await HandleResponseAsync<T>(response, ct);
    }

    private async ValueTask<TResponse> PostJsonAsync<TRequest, TResponse>(
        string uri,
        TRequest requestBody,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Content = JsonContent.Create(requestBody, options: _jsonOptions);

        using var response = await _httpClient.SendAsync(request, ct);
        return await HandleResponseAsync<TResponse>(response, ct);
    }

    private async ValueTask<T> HandleResponseAsync<T>(HttpResponseMessage response, CancellationToken ct)
        => response.IsSuccessStatusCode switch
        {
            true => await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct) switch
            {
                T content => content,
                null => throw new AsteraClientException(response.StatusCode, "Failed to deserialize successful response")
            },
            false => await ThrowForErrorResponseAsync<T>(response, ct)
        };

    private async ValueTask<T> ThrowForErrorResponseAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        var rawContent = await response.Content.ReadAsStringAsync(ct);

        var exception = TryParseErrorResponse(rawContent) switch
        {
            { } errorResponse => new AsteraClientException(response.StatusCode, errorResponse, rawContent),
            null => new AsteraClientException(
                response.StatusCode,
                $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}",
                rawContent: rawContent)
        };

        throw exception;
    }

    private ApiErrorResponse? TryParseErrorResponse(string rawContent)
    {
        try
        {
            return JsonSerializer.Deserialize<ApiErrorResponse>(rawContent, _jsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
