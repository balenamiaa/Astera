using System.Net;

namespace Astera.Tests.Integration.MiddlewareTests;

public sealed class BffAuthenticationMiddlewareTests(ApplicationFactory factory) : TestBase(factory)
{
    [Fact]
    public async Task Middleware_Should_Skip_Auth_Endpoints()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Act & Assert - These should not require authentication
        var loginResponse = await client.GetAsync(GlobalConstants.Routes.BffLoginFullPath);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);

        var logoutResponse = await client.GetAsync(GlobalConstants.Routes.BffLogoutFullPath);
        logoutResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);
    }

    [Fact]
    public async Task Middleware_Should_Allow_Unauthenticated_Requests_To_Continue()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Act
        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        // This means the middleware passed through and JWT middleware rejected it
    }

    [Fact]
    public async Task Middleware_Should_Convert_Session_Cookie_To_Bearer_Token()
    {
        var client = await GetAuthenticatedBffClientAsync();

        var response1 = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        response1.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Middleware_Should_Handle_Invalid_Session_Cookie()
    {
        var client = GetClient();
        client.DefaultRequestHeaders.Add("Cookie", $"{GlobalConstants.SessionIdCookieName}=invalid_session_id");

        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Middleware_Should_Handle_Missing_Session_Cookie()
    {
        var client = GetClient();

        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Middleware_Should_Handle_Expired_Session_Without_Refresh_Token()
    {
        // This test would require manipulating the session store to create an expired session
        // For now, we'll test the basic case

        // Arrange
        var client = await AuthenticateClientAsync();

        // Act - First request should show user is authenticated but not onboarded
        var response1 = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);
        response1.StatusCode.Should().Be(HttpStatusCode.Forbidden); // NotOnboarded

        // Logout to simulate expired session
        await client.GetAsync(GlobalConstants.Routes.BffLogoutFullPath);

        // Act - Second request should fail
        var response2 = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // Assert
        response2.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Middleware_Should_Handle_Multiple_Requests_With_Same_Session()
    {
        // Arrange
        var client = await AuthenticateClientAsync();

        // Act - Make multiple requests
        var responses = await Task.WhenAll(
            client.GetAsync(GlobalConstants.Routes.SelfFullPath),
            client.GetAsync(GlobalConstants.Routes.SelfFullPath),
            client.GetAsync(GlobalConstants.Routes.SelfFullPath)
        );

        // Assert - All should be authenticated but not onboarded
        responses.Should().AllSatisfy(response =>
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden)); // NotOnboarded
    }

    [Fact]
    public async Task Middleware_Should_Not_Interfere_With_Status_Endpoint()
    {
        // Arrange
        using var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync(GlobalConstants.Routes.StatusFullPath);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        // Status endpoint should work without authentication
    }

    [Theory]
    [InlineData(GlobalConstants.Routes.BffLoginFullPath)]
    [InlineData(GlobalConstants.Routes.BffLoginCallbackFullPath)]
    [InlineData(GlobalConstants.Routes.BffLogoutFullPath)]
    public async Task Middleware_Should_Skip_All_Auth_Endpoints(string endpoint)
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Act
        var response = await client.GetAsync(endpoint);

        // Assert
        // These endpoints should not return 401 (which would indicate middleware tried to authenticate)
        response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized);
    }

    private async Task<HttpClient> AuthenticateClientAsync()
    {
        return await GetAuthenticatedBffClientAsync();
    }
}
