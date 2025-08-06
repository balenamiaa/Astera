using Astera.Api.Helpers;

namespace Astera.Tests.Unit.Helpers;

public sealed class PkceHelperTests
{
    [Fact]
    public void GenerateCodeVerifier_Should_Return_Valid_Length()
    {
        // Act
        var codeVerifier = PkceHelper.GenerateCodeVerifier();

        // Assert
        codeVerifier.Should().NotBeNullOrEmpty();
        codeVerifier.Length.Should().BeGreaterThanOrEqualTo(43); // RFC 7636 minimum length
    }

    [Fact]
    public void GenerateCodeVerifier_Should_Use_Valid_Characters()
    {
        // Act
        var codeVerifier = PkceHelper.GenerateCodeVerifier();

        // Assert
        codeVerifier.Should().MatchRegex("^[A-Za-z0-9\\-\\._~]+$");
    }

    [Fact]
    public void GenerateCodeVerifier_Should_Generate_Unique_Values()
    {
        // Act
        var verifier1 = PkceHelper.GenerateCodeVerifier();
        var verifier2 = PkceHelper.GenerateCodeVerifier();

        // Assert
        verifier1.Should().NotBe(verifier2);
    }

    [Fact]
    public void GenerateCodeChallenge_Should_Return_Expected_Length()
    {
        // Arrange
        var codeVerifier = "test-code-verifier-1234567890";

        // Act
        var codeChallenge = PkceHelper.GenerateCodeChallenge(codeVerifier);

        // Assert
        codeChallenge.Should().NotBeNullOrEmpty();
        codeChallenge.Length.Should().Be(43); // Base64url encoded SHA256 hash
    }

    [Fact]
    public void GenerateCodeChallenge_Should_Be_Deterministic()
    {
        // Arrange
        var codeVerifier = "test-code-verifier-1234567890";

        // Act
        var challenge1 = PkceHelper.GenerateCodeChallenge(codeVerifier);
        var challenge2 = PkceHelper.GenerateCodeChallenge(codeVerifier);

        // Assert
        challenge1.Should().Be(challenge2);
    }

    [Fact]
    public void GenerateCodeChallenge_Should_Use_Base64Url_Encoding()
    {
        // Arrange
        var codeVerifier = "test-code-verifier-1234567890";

        // Act
        var codeChallenge = PkceHelper.GenerateCodeChallenge(codeVerifier);

        // Assert
        // Base64Url should not contain +, /, or = characters
        codeChallenge.Should().NotContain("+");
        codeChallenge.Should().NotContain("/");
        codeChallenge.Should().NotContain("=");
        codeChallenge.Should().MatchRegex("^[A-Za-z0-9\\-_]+$");
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("a-very-long-code-verifier-that-exceeds-normal-length-expectations")]
    public void GenerateCodeChallenge_Should_Handle_Different_Input_Lengths(string codeVerifier)
    {
        // Act
        var codeChallenge = PkceHelper.GenerateCodeChallenge(codeVerifier);

        // Assert
        codeChallenge.Should().NotBeNullOrEmpty();
        codeChallenge.Length.Should().Be(43);
    }
}
