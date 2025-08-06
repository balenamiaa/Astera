using Astera.Tests.Unit.Helpers;

namespace Astera.Tests.Unit.ModelTests.Options;

public sealed class DatabaseOptionsTests
{
    [Fact]
    public void valid_database_options_must_succeed()
    {
        // ~~~ Arrange ~~~
        var options = new DatabaseOptions
        {
            ConnectionString = "Host=localhost:5432;"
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
        var options = new DatabaseOptions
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
        var options = new DatabaseOptions
        {
            ConnectionString = string.Empty
        };

        // ~~~ Act ~~~
        var result = ValidationHelper.ValidateObject(options);

        // ~~~ Assert ~~~
        result.Should().BeFalse();
    }
}
