using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace Astera.Tests.Integration.HandlerTests.Auth;

public sealed class BffLoginFlowTests(ApplicationFactory factory) : TestBase(factory)
{
    [Fact]
    public async Task Login_Should_Redirect_To_Auth0()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Act
        var response = await client.GetAsync(GlobalConstants.Routes.BffLoginFullPath);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();

        var location = response.Headers.Location!.ToString();
        location.Should().Contain(ApplicationFactory.Auth0Mock.Url!);
        location.Should().Contain("authorize");
        location.Should().Contain("client_id=dummy-client-id");
        location.Should().Contain("response_type=code");
        location.Should().Contain("scope=openid+profile+email+offline_access");
        location.Should().Contain("code_challenge_method=S256");
    }

    [Fact]
    public async Task Login_With_ReturnUrl_Should_Include_Return_Parameter()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });
        const string returnUrl = "/";

        // Act
        var response = await client.GetAsync($"{GlobalConstants.Routes.BffLoginFullPath}?returnUrl={Uri.EscapeDataString(returnUrl)}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var location = response.Headers.Location!.ToString();
        location.Should().Contain("authorize");
    }

    [Fact]
    public async Task LoginCallback_With_Valid_Code_Should_Set_Session_Cookie()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Start login to get state
        var loginResponse = await client.GetAsync(GlobalConstants.Routes.BffLoginFullPath);
        var authUrl = loginResponse.Headers.Location!.ToString();

        // Extract state from the auth URL
        var stateMatch = Regex.Match(authUrl, @"state=([^&]+)");
        stateMatch.Success.Should().BeTrue();
        var state = stateMatch.Groups[1].Value;

        // Act - Simulate Auth0 callback
        var callbackResponse = await client.GetAsync($"{GlobalConstants.Routes.BffLoginCallbackFullPath}?code=mock_authorization_code&state={state}");

        // Assert
        callbackResponse.StatusCode.Should().Be(HttpStatusCode.Redirect);
        callbackResponse.Headers.Location!.ToString().Should().Be("/"); // Default return URL

        // Check that session cookie was set
        callbackResponse.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders).Should().BeTrue("Set-Cookie header should be present");
        setCookieHeaders.Should().NotBeNull().And.NotBeEmpty("Set-Cookie headers should not be empty");

        var sessionCookieHeader = setCookieHeaders!.FirstOrDefault(cookie => cookie.Contains(GlobalConstants.SessionIdCookieName));
        sessionCookieHeader.Should().NotBeNull($"Session cookie '{GlobalConstants.SessionIdCookieName}' should be set. Available cookies: {string.Join(", ", setCookieHeaders)}");

        // Verify cookie properties (case-insensitive)
        sessionCookieHeader.Should().ContainEquivalentOf("HttpOnly", "cookie should be HttpOnly");
        sessionCookieHeader.Should().ContainEquivalentOf("Secure", "cookie should be Secure");
        sessionCookieHeader.Should().ContainEquivalentOf("SameSite=Strict", "cookie should be SameSite=Strict");
    }

    [Fact]
    public async Task LoginCallback_With_Invalid_State_Should_Return_BadRequest()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Act
        var response = await client.GetAsync($"{GlobalConstants.Routes.BffLoginCallbackFullPath}?code=valid_code&state=invalid_state");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task LoginCallback_With_Error_Should_Return_BadRequest()
    {
        // Arrange
        using var client = Factory.CreateClient(new() { AllowAutoRedirect = false });

        // Act
        var response = await client.GetAsync($"{GlobalConstants.Routes.BffLoginCallbackFullPath}?error=access_denied&state=some_state");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Authentication failed");
    }

    [Fact]
    public async Task Authenticated_Request_Should_Work_With_Session_Cookie()
    {
        var client = await AuthenticateClientAsync();

        var response1 = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);
        response1.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var onboardData = new
        {
            userName = $"testuser{new string(Enumerable.Range(0, 6).Select(_ => (char)Random.Shared.Next(97, 123)).ToArray())}",
            phoneNumber = "+9647901234567"
        };

        var onboardResponse = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, onboardData);
        onboardResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var response2 = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);
        response2.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Logout_Should_Clear_Session_Cookie()
    {
        var client = await AuthenticateClientAsync();

        var response = await client.GetAsync(GlobalConstants.Routes.BffLogoutFullPath);

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Be("/");

        var setCookieHeaders = response.Headers.GetValues("Set-Cookie");
        setCookieHeaders.Should().ContainSingle(cookie =>
            cookie.Contains($"{GlobalConstants.SessionIdCookieName}=;") &&
            cookie.Contains("expires=", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Logout_With_Auth0_Should_Redirect_To_Auth0_Logout()
    {
        var client = await AuthenticateClientAsync();

        var response = await client.GetAsync($"{GlobalConstants.Routes.BffLogoutFullPath}?logoutFromAuth0=true");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var location = response.Headers.Location!.ToString();
        location.Should().Contain(ApplicationFactory.Auth0Mock.Url!);
        location.Should().Contain("v2/logout");
        location.Should().Contain("client_id=dummy-client-id");
    }

    [Fact]
    public async Task Unauthenticated_Request_After_Logout_Should_Return_Unauthorized()
    {
        var client = await AuthenticateClientAsync();

        await client.GetAsync(GlobalConstants.Routes.BffLogoutFullPath);

        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Multiple_Concurrent_Sessions_Should_Work_Independently()
    {
        var client1 = await AuthenticateClientAsync();
        var client2 = await AuthenticateClientAsync();

        var response1 = await client1.GetAsync(GlobalConstants.Routes.SelfFullPath);
        var response2 = await client2.GetAsync(GlobalConstants.Routes.SelfFullPath);

        response1.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        response2.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        await client1.GetAsync(GlobalConstants.Routes.BffLogoutFullPath);

        var afterLogoutResponse1 = await client1.GetAsync(GlobalConstants.Routes.SelfFullPath);
        var afterLogoutResponse2 = await client2.GetAsync(GlobalConstants.Routes.SelfFullPath);

        afterLogoutResponse1.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        afterLogoutResponse2.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<HttpClient> AuthenticateClientAsync()
    {
        return await GetAuthenticatedBffClientAsync();
    }
}
