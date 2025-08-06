using System.Net;
using System.Net.Http.Json;

namespace Astera.Tests.Integration.HandlerTests;

public sealed class GetSelfTests(ApplicationFactory factory) : TestBase(factory)
{
    [Fact]
    public async Task onboarded_user_must_get_self_successfully()
    {
        // ~~~ Arrange ~~~
        var user = CreateUser();
        var client = GetClient(user);
        await SeedData(user);

        var userAuthOId = user.Claims!.First(c => c.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId).ClaimValue;

        // ~~~ Act ~~~
        var response = await client.GetAsync(GlobalConstants.Routes.SelfFullPath);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<SelfResponse>>();

        apiResponse.Should().NotBeNull();
        var selfResponse = apiResponse.Data;

        selfResponse.Should().NotBeNull();
        selfResponse.UserName.Should().Be(user.UserName);
        selfResponse.Email.Should().Be(user.Email);
        selfResponse.PhoneNumber.Should().Be(user.PhoneNumber);
        selfResponse.Claims.Should().Contain(claim =>
            claim.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId
            && claim.Value == userAuthOId);
    }
}
