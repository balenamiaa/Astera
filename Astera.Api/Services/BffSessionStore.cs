using System.Text.Json;
using Astera.Api.Abstractions;
using Astera.Api.Models;
using Astera.Shared;
using Microsoft.Extensions.Caching.Distributed;

namespace Astera.Api.Services;

/// <summary>
/// Redis-backed implementation of BFF session storage.
/// </summary>
public sealed class BffSessionStore : IBffSessionStore
{
    private readonly IDistributedCache _distributedCache;
    private readonly JsonSerializerOptions _jsonOptions;

    private const string SessionKeyPrefix = "bff:session:";
    private const string HandshakeKeyPrefix = "bff:handshake:";

    public BffSessionStore(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task SetSessionAsync(string sessionId, BffSessionData sessionData, CancellationToken ct = default)
    {
        var key = SessionKeyPrefix + sessionId;
        var json = JsonSerializer.Serialize(sessionData, _jsonOptions);

        var options = string.IsNullOrEmpty(sessionData.RefreshToken) switch
        {
            false => new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = GlobalConstants.SessionDataExpiration },
            true => new DistributedCacheEntryOptions { AbsoluteExpiration = sessionData.ExpiresAt } // No refresh token, so we can't refresh the session.
        };

        await _distributedCache.SetStringAsync(key, json, options, ct);
    }

    public async Task<BffSessionData?> GetSessionAsync(string sessionId, CancellationToken ct = default)
    {
        var key = SessionKeyPrefix + sessionId;
        var json = await _distributedCache.GetStringAsync(key, ct);

        return json is null
            ? null
            : JsonSerializer.Deserialize<BffSessionData>(json, _jsonOptions);
    }

    public async Task RemoveSessionAsync(string sessionId, CancellationToken ct = default)
    {
        var key = SessionKeyPrefix + sessionId;
        await _distributedCache.RemoveAsync(key, ct);
    }

    public async Task SetLoginHandshakeAsync(string state, LoginHandshakeData handshakeData, CancellationToken ct = default)
    {
        var key = HandshakeKeyPrefix + state;
        var json = JsonSerializer.Serialize(handshakeData, _jsonOptions);

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = GlobalConstants.LoginHandshakeDataExpiration
        };

        await _distributedCache.SetStringAsync(key, json, options, ct);
    }

    public async Task<LoginHandshakeData?> ConsumeLoginHandshakeAsync(string state, CancellationToken ct = default)
    {
        var key = HandshakeKeyPrefix + state;
        var json = await _distributedCache.GetStringAsync(key, ct);

        if (json is null)
            return null;

        await _distributedCache.RemoveAsync(key, ct);

        return JsonSerializer.Deserialize<LoginHandshakeData>(json, _jsonOptions);
    }
}
