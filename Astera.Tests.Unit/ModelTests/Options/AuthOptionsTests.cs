using Astera.Tests.Unit.Helpers;

namespace Astera.Tests.Unit.ModelTests.Options;

public sealed class AuthOptionsTests
{
    private static AuthOptions CreateAuthOptions(
        string? authorityUrl = "https://localhost:6379",
        string? audience = "some-api",
        string? clientId = "some-client-id",
        string? clientSecret = "some-client-secret") => new()
        {
            AuthorityUrl = authorityUrl!,
            Audience = audience!,
            ClientId = clientId!,
            ClientSecret = clientSecret!
        };

    [Fact]
    public void valid_auth_options_must_succeed()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions();

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeTrue();
    }

    [Fact]
    public void authority_url_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(authorityUrl: null);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void authority_url_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(authorityUrl: string.Empty);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void authority_url_must_not_be_longer_than_100_characters()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(authorityUrl: "https://localhost:6379" + new string('1', 100));

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void authority_url_must_be_valid_url()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(authorityUrl: "invalid_url");

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void audience_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(audience: null);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void audience_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(audience: string.Empty);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void client_id_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(clientId: null);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void client_id_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(clientId: string.Empty);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void client_secret_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(clientSecret: null);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void client_secret_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var options = CreateAuthOptions(clientSecret: string.Empty);

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }
}
