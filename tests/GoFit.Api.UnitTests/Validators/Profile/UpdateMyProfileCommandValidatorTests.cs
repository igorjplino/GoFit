using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.Profile.Commands;
using GoFit.Application.EntitiesActions.Profile.Validators;

namespace GoFit.Api.UnitTests.Validators.Profile;

public class UpdateMyProfileCommandValidatorTests
{
    private readonly UpdateMyProfileCommandValidator _validator;

    public UpdateMyProfileCommandValidatorTests()
    {
        _validator = new UpdateMyProfileCommandValidator();
    }

    [Fact]
    [Trait("Profile", "Name")]
    public async Task WhenNameIsNull_ShouldFail()
    {
        var command = new UpdateMyProfileCommand(Name: null!);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    [Trait("Profile", "Name")]
    public async Task WhenNameIsEmpty_ShouldFail()
    {
        var command = new UpdateMyProfileCommand(Name: string.Empty);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    [Trait("Profile", "Name")]
    public async Task WhenNameHasLessThan3Chars_ShouldFail()
    {
        var command = new UpdateMyProfileCommand(Name: "ab");

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    [Trait("Profile", "Name")]
    public async Task WhenNameHasMoreThan200Chars_ShouldFail()
    {
        var command = new UpdateMyProfileCommand(Name: new string('a', 201));

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    [Trait("Profile", "Name")]
    public async Task WhenNameHasExactly200Chars_ShouldNotFail()
    {
        var command = new UpdateMyProfileCommand(Name: new string('a', 200));

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    [Trait("Profile", "Name")]
    public async Task WhenNameIsCorrect_ShouldNotFail()
    {
        var command = new UpdateMyProfileCommand(Name: "Igor Lino");

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Name);
    }
}
