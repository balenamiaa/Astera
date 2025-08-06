using System.Net;
using System.Net.Http.Json;
using Bogus;

namespace Astera.Tests.Integration.HandlerTests.Users;

public sealed class OnboardUserTests(ApplicationFactory factory) : TestBase(factory)
{
    private readonly Faker<OnboardUserRequest> _requestFaker = new();

    [Fact]
    public async Task valid_user_must_be_onboarded_successfully()
    {
        // ~~~ Arrange ~~~
        var request = _requestFaker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, IdentityOptions.User.AllowedUserNameCharacters))
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        var user = CreateUser();
        var userAuthOId = user.Claims!.First(c => c.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId).ClaimValue;
        var client = GetClient(user);

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, request);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<UserResponse>>();

        apiResponse.Should().NotBeNull();
        var userResponse = apiResponse.Data;

        userResponse.Should().NotBeNull();
        userResponse.UserName.Should().Be(request.UserName);
        userResponse.Email.Should().Be(user.Email);
        userResponse.EmailVerified.Should().Be(true);
        userResponse.PhoneNumber.Should().Be(request.PhoneNumber);
        userResponse.PhoneNumberConfirmed.Should().Be(true);
        userResponse.IsBanned.Should().Be(false);
        userResponse.Claims.Should().Contain(claim =>
            claim.ClaimType == GlobalConstants.ClaimTypes.AuthZeroId
            && claim.Value == userAuthOId);
    }

    [Fact]
    public async Task context_user_must_not_be_already_onboarded()
    {
        // ~~~ Arrange ~~~
        var request = _requestFaker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, IdentityOptions.User.AllowedUserNameCharacters))
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        var user = CreateUser();
        var client = GetClient(user);
        await SeedData(user);

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, request);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
    }

    [Fact]
    public async Task username_must_be_unique()
    {
        // ~~~ Arrange ~~~
        var users = CreateUsers(2);
        var contextUser = users[0];
        var dbUser = users[1];

        var client = GetClient(contextUser);
        await SeedData(dbUser);

        var request = _requestFaker
            .RuleFor(req => req.UserName, _ => dbUser.UserName)
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, request);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var errorResponse = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        errorResponse.Should().NotBeNull();
        errorResponse.Errors.Should().HaveCount(1);
        errorResponse.Errors[0].Title.Should().Be("Uniqueness Violation");
    }

    [Fact]
    public async Task username_must_be_valid()
    {
        // ~~~ Arrange ~~~
        var request = _requestFaker
            .RuleFor(req => req.UserName, _ => "00invalidUserName00")
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        var client = GetClient(CreateUser());

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, request);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var errorResponse = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        errorResponse.Should().NotBeNull();
        errorResponse.Errors.Should().HaveCount(1);
        errorResponse.Errors[0].Title.Should().Be("InvalidUserName");
    }

    [Fact]
    public async Task email_must_be_valid()
    {
        // ~~~ Arrange ~~~
        var request = _requestFaker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, IdentityOptions.User.AllowedUserNameCharacters))
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        var user = CreateUser();
        user.Email = "invalid_email";
        var client = GetClient(user);

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, request);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var errorResponse = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        errorResponse.Should().NotBeNull();
        errorResponse.Errors.Should().HaveCount(1);
        errorResponse.Errors[0].Title.Should().Be("InvalidEmail");
    }

    [Fact]
    public async Task email_must_be_unique()
    {
        // ~~~ Arrange ~~~
        var request = _requestFaker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, IdentityOptions.User.AllowedUserNameCharacters))
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        var users = CreateUsers(2);
        var contextUser = users[0];
        var dbUser = users[1];

        dbUser.Email = contextUser.Email;
        dbUser.NormalizedEmail = contextUser.NormalizedEmail;

        var client = GetClient(contextUser);
        await SeedData(dbUser);

        // ~~~ Act ~~~
        var response = await client.PostAsJsonAsync(GlobalConstants.Routes.OnboardUserFullPath, request);

        // ~~~ Assert ~~~
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var errorResponse = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        errorResponse.Should().NotBeNull();
        errorResponse.Errors.Should().HaveCount(1);
        errorResponse.Errors[0].Title.Should().Be("DuplicateEmail");
    }
}
