using Bogus;
using FluentValidation;
using FluentValidation.TestHelper;
using NanoidDotNet;
using Astera.Tests.Unit.Constants;
using Astera.Shared.Validators;

namespace Astera.Tests.Unit.ModelTests.Requests;

public sealed class OnboardUserRequestTests
{
    private readonly Faker<OnboardUserRequest> _faker = new();
    private readonly OnboardUserRequestValidator _validator = new();

    public OnboardUserRequestTests()
    {
        _validator.RuleLevelCascadeMode = CascadeMode.Stop;
        _validator.ClassLevelCascadeMode = CascadeMode.Stop;
    }

    [Fact]
    public void valid_request_must_succeed()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, Nanoid.Alphabets.Letters))
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void username_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, _ => null!)
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldHaveValidationErrorFor(req => req.UserName)
            .WithErrorCode(FluentValidationErrorCodes.NotEmpty)
            .Only();
    }

    [Fact]
    public void username_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, _ => string.Empty)
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldHaveValidationErrorFor(req => req.UserName)
            .WithErrorCode(FluentValidationErrorCodes.NotEmpty)
            .Only();
    }

    [Fact]
    public void username_must_not_be_shorter_than_3_letters()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, _ => "ab")
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldHaveValidationErrorFor(req => req.UserName)
            .WithErrorCode(FluentValidationErrorCodes.MinimumLength)
            .Only();
    }

    [Fact]
    public void username_must_not_be_longer_than_25_letters()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, _ => "abcdefghijklmnopqrstuvwxyz")
            .RuleFor(req => req.PhoneNumber, f => f.Phone.PhoneNumber("+964750#######"))
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldHaveValidationErrorFor(req => req.UserName)
            .WithErrorCode(FluentValidationErrorCodes.MaximumLength)
            .Only();
    }

    [Fact]
    public void phone_number_must_not_be_null()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, Nanoid.Alphabets.Letters))
            .RuleFor(req => req.PhoneNumber, _ => null!)
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldHaveValidationErrorFor(req => req.PhoneNumber)
            .WithErrorCode(FluentValidationErrorCodes.NotEmpty)
            .Only();
    }

    [Fact]
    public void phone_number_must_not_be_empty()
    {
        // ~~~ Arrange ~~~
        var request = _faker
            .RuleFor(req => req.UserName, f => f.Random.String2(3, 25, Nanoid.Alphabets.Letters))
            .RuleFor(req => req.PhoneNumber, _ => string.Empty)
            .Generate();

        // ~~~ Act ~~~
        var result = _validator.TestValidate(request);

        // ~~~ Assert ~~~
        result.ShouldHaveValidationErrorFor(req => req.PhoneNumber)
            .WithErrorCode(FluentValidationErrorCodes.NotEmpty)
            .Only();
    }
}
