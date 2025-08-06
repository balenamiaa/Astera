namespace Astera.Tests.Integration.HandlerTests;

public sealed class OpenApiTests(ApplicationFactory factory) : TestBase(factory)
{
    [Fact]
    public async Task get_open_api_should_return_json_spec()
    {
        // ~~~ Arrange ~~~
        var client = GetClient();

        // ~~~ Act ~~~
        var response = await client.GetStringAsync($"/openapi/{GlobalConstants.Routes.ApiVersion}.json");

        // ~~~ Assert ~~~
        response.Should().NotBeNullOrEmpty();
    }
}
