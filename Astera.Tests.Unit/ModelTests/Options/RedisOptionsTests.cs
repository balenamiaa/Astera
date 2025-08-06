using Astera.Tests.Unit.Helpers;

namespace Astera.Tests.Unit.ModelTests.Options;

public sealed class RedisOptionsTests
{
    [Fact]
    public void valid_redis_options_must_succeed()
    {
        // ~~~ Arrange ~~~
        var options = new RedisOptions
        {
            ConnectionString = "localhost:6379"
        };

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeTrue();
    }

    [Fact]
    public void connection_string_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var options = new RedisOptions
        {
            ConnectionString = null!
        };

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }

    [Fact]
    public void connection_string_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var options = new RedisOptions
        {
            ConnectionString = string.Empty
        };

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }
}
