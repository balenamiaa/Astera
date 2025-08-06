using System.Net;
using System.Net.Http.Json;

namespace Astera.Tests.Integration.MiddlewareTests;

public sealed class OnboardingMiddlewareTests(ApplicationFactory factory) : TestBase(factory)
{
    [Fact]
    public async Task unauthenticated_call_should_succeed_for_anonymous_endpoint()
    {
        // ~~~ Arrange ~~~
        var client = GetClient();

        // ~~~ Act ~~~
        var response = await client.GetAsync(GlobalConstants.Routes.StatusFullPath);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task unauthenticated_call_should_fail_for_protected_endpoint()
    {
        // ~~~ Arrange ~~~
        var client = GetClient();

        // ~~~ Act ~~~
        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task authenticated_call_should_succeed_for_skipped_endpoint()
    {
        // ~~~ Arrange ~~~
        var client = GetClient(CreateUser());

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, new { });

        // ~~~ Assert ~~~
        // This will fail because the endpoint validation will fail, but it proves the middleware was skipped
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task authenticated_non_onboarded_user_should_be_forbidden_for_protected_endpoint()
    {
        // ~~~ Arrange ~~~
        var client = GetClient(CreateUser());

        // ~~~ Act ~~~
        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        error!.Errors[0].Code.Should().Be("NotOnboarded");
    }

    [Fact]
    public async Task authenticated_banned_user_should_be_forbidden_for_protected_endpoint()
    {
        // ~~~ Arrange ~~~
        var user = CreateUser(isBanned: true);
        var client = GetClient(user);
        await SeedData(user);

        // ~~~ Act ~~~
        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        error!.Errors[0].Code.Should().Be("Banned");
    }

    [Fact]
    public async Task authenticated_onboarded_user_should_succeed_for_protected_endpoint()
    {
        // ~~~ Arrange ~~~
        var user = CreateUser();
        var client = GetClient(user);
        await SeedData(user);

        // ~~~ Act ~~~
        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
