using Astera.Api.Models;
using Astera.Api.Services;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Astera.Tests.Unit.Services;

public sealed class BffSessionStoreTests
{
    private readonly BffSessionStore _sessionStore;
    private readonly IDistributedCache _distributedCache;

    public BffSessionStoreTests()
    {
        _distributedCache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        _sessionStore = new BffSessionStore(_distributedCache);
    }

    [Fact]
    public async Task SetSessionAsync_Should_Store_Session_Data()
    {
        // Arrange
        var sessionId = "test-session-id";
        var sessionData = new BffSessionData
        {
            AccessToken = "access-token",
            RefreshToken = "refresh-token",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1),
            UserId = "user-123"
        };

        // Act
        await _sessionStore.SetSessionAsync(sessionId, sessionData);

        // Assert
        var retrievedData = await _sessionStore.GetSessionAsync(sessionId);
        retrievedData.Should().NotBeNull();
        retrievedData!.AccessToken.Should().Be(sessionData.AccessToken);
        retrievedData.RefreshToken.Should().Be(sessionData.RefreshToken);
        retrievedData.ExpiresAt.Should().BeCloseTo(sessionData.ExpiresAt, TimeSpan.FromSeconds(1));
        retrievedData.UserId.Should().Be(sessionData.UserId);
    }

    [Fact]
    public async Task GetSessionAsync_Should_Return_Null_For_Nonexistent_Session()
    {
        // Arrange
        var sessionId = "nonexistent-session";

        // Act
        var result = await _sessionStore.GetSessionAsync(sessionId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveSessionAsync_Should_Delete_Session()
    {
        // Arrange
        var sessionId = "test-session-id";
        var sessionData = new BffSessionData
        {
            AccessToken = "access-token",
            RefreshToken = "refresh-token",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1),
            UserId = "user-123"
        };

        await _sessionStore.SetSessionAsync(sessionId, sessionData);

        // Act
        await _sessionStore.RemoveSessionAsync(sessionId);

        // Assert
        var result = await _sessionStore.GetSessionAsync(sessionId);
        result.Should().BeNull();
    }

    [Fact]
    public async Task SetLoginHandshakeAsync_Should_Store_Handshake_Data()
    {
        // Arrange
        var state = "test-state";
        var handshakeData = new LoginHandshakeData
        {
            CodeVerifier = "code-verifier",
            ReturnUrl = "/return",
            CreatedAt = DateTimeOffset.UtcNow
        };

        // Act
        await _sessionStore.SetLoginHandshakeAsync(state, handshakeData);

        // Assert
        var retrievedData = await _sessionStore.ConsumeLoginHandshakeAsync(state);
        retrievedData.Should().NotBeNull();
        retrievedData!.CodeVerifier.Should().Be(handshakeData.CodeVerifier);
        retrievedData.ReturnUrl.Should().Be(handshakeData.ReturnUrl);
        retrievedData.CreatedAt.Should().BeCloseTo(handshakeData.CreatedAt, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task ConsumeLoginHandshakeAsync_Should_Remove_Data_After_Reading()
    {
        // Arrange
        var state = "test-state";
        var handshakeData = new LoginHandshakeData
        {
            CodeVerifier = "code-verifier",
            ReturnUrl = "/return",
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _sessionStore.SetLoginHandshakeAsync(state, handshakeData);

        // Act
        var firstCall = await _sessionStore.ConsumeLoginHandshakeAsync(state);
        var secondCall = await _sessionStore.ConsumeLoginHandshakeAsync(state);

        // Assert
        firstCall.Should().NotBeNull();
        secondCall.Should().BeNull();
    }

    [Fact]
    public async Task ConsumeLoginHandshakeAsync_Should_Return_Null_For_Nonexistent_State()
    {
        // Arrange
        var state = "nonexistent-state";

        // Act
        var result = await _sessionStore.ConsumeLoginHandshakeAsync(state);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task SessionData_Should_Serialize_And_Deserialize_Correctly()
    {
        // Arrange
        var sessionId = "serialization-test";
        var originalData = new BffSessionData
        {
            AccessToken = "access-token-with-special-chars!@#$%",
            RefreshToken = null, // Test null handling
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(30),
            UserId = "user-with-special-chars!@#"
        };

        // Act
        await _sessionStore.SetSessionAsync(sessionId, originalData);
        var deserializedData = await _sessionStore.GetSessionAsync(sessionId);

        // Assert
        deserializedData.Should().NotBeNull();
        deserializedData!.AccessToken.Should().Be(originalData.AccessToken);
        deserializedData.RefreshToken.Should().BeNull();
        deserializedData.ExpiresAt.Should().BeCloseTo(originalData.ExpiresAt, TimeSpan.FromSeconds(1));
        deserializedData.UserId.Should().Be(originalData.UserId);
    }
}
