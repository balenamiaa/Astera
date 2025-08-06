using System.Diagnostics;
using System.Net.Http.Json;

namespace Astera.Tests.Integration.HandlerTests;

public sealed class StatusTests(ApplicationFactory factory) : TestBase(factory)
{
    [Fact]
    public async Task get_status_should_return_valid_api_status()
    {
        // Arrange
        var client = GetClient();
        var expectedResponse = new StatusResponse
        {
            Name = GlobalConstants.AppName,
            Host = Environment.MachineName,
            Version = typeof(Program).Assembly.GetName().Version!.ToString(3),
            StartTime = Process.GetCurrentProcess().StartTime,
        };

        // Act
        var response = await client.GetFromJsonAsync<StatusResponse>(GlobalConstants.Routes.StatusFullPath);

        // ~~~ Assert ~~~
        response.Should().NotBeNull();
        response.Name.Should().Be(expectedResponse.Name);
        response.Host.Should().Be(expectedResponse.Host);
        response.Version.Should().Be(expectedResponse.Version);
        response.StartTime.Should().Be(expectedResponse.StartTime);
    }
}
