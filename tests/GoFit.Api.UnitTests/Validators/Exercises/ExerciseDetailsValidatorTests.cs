using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.Exercises.Commands;
using GoFit.Application.EntitiesActions.Exercises.Validators;
using GoFit.Application.Interfaces;
using GoFit.Domain.Enums;

namespace GoFit.Api.UnitTests.Validators.Exercises;

public class ExerciseDetailsValidatorTests
{
    private readonly ExerciseDetailsValidator _validator = new();

    private static CreateExerciseCommand ValidCommand() => new(
        Name: "Barbell Bench Press",
        PrimaryMuscleGroup: MuscleGroup.Chest,
        Category: ExerciseCategory.Strength,
        SecondaryMuscleGroups: [MuscleGroup.Triceps, MuscleGroup.Shoulders],
        Instructions: ["Lie on the bench.", "Lower the bar to your chest.", "Press it back up."],
        Tips: ["Keep your shoulder blades back."]);

    [Fact]
    [Trait("Exercise", "Details")]
    public void WhenAllDetailsAreValid_ShouldNotFail()
    {
        var result = _validator.TestValidate(ValidCommand());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("Exercise", "Details")]
    public void WhenListsAreNull_ShouldNotFail()
    {
        var command = ValidCommand() with { SecondaryMuscleGroups = null, Instructions = null, Tips = null };

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("Exercise", "PrimaryMuscleGroup")]
    public void WhenPrimaryMuscleGroupIsMissing_ShouldFail()
    {
        var command = ValidCommand() with { PrimaryMuscleGroup = default };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PrimaryMuscleGroup);
    }

    [Fact]
    [Trait("Exercise", "PrimaryMuscleGroup")]
    public void WhenPrimaryMuscleGroupIsOutOfRange_ShouldFail()
    {
        var command = ValidCommand() with { PrimaryMuscleGroup = (MuscleGroup)999 };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PrimaryMuscleGroup);
    }

    [Fact]
    [Trait("Exercise", "Category")]
    public void WhenCategoryIsMissing_ShouldFail()
    {
        var command = ValidCommand() with { Category = default };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Category);
    }

    [Fact]
    [Trait("Exercise", "SecondaryMuscleGroups")]
    public void WhenSecondaryContainsThePrimary_ShouldFail()
    {
        var command = ValidCommand() with { SecondaryMuscleGroups = [MuscleGroup.Triceps, MuscleGroup.Chest] };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.SecondaryMuscleGroups);
    }

    [Fact]
    [Trait("Exercise", "SecondaryMuscleGroups")]
    public void WhenSecondaryHasDuplicates_ShouldFail()
    {
        var command = ValidCommand() with { SecondaryMuscleGroups = [MuscleGroup.Triceps, MuscleGroup.Triceps] };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.SecondaryMuscleGroups);
    }

    [Fact]
    [Trait("Exercise", "SecondaryMuscleGroups")]
    public void WhenSecondaryHasAnInvalidValue_ShouldFail()
    {
        var command = ValidCommand() with { SecondaryMuscleGroups = [(MuscleGroup)999] };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("SecondaryMuscleGroups[0]");
    }

    [Fact]
    [Trait("Exercise", "Instructions")]
    public void WhenThereAreTooManyInstructions_ShouldFail()
    {
        var instructions = Enumerable.Range(1, ExerciseDetailsValidator.MaxInstructions + 1)
            .Select(i => $"Step number {i}")
            .ToList();
        var command = ValidCommand() with { Instructions = instructions };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Instructions);
    }

    [Theory]
    [Trait("Exercise", "Instructions")]
    [InlineData("")]
    [InlineData("ab")]
    public void WhenAnInstructionIsTooShort_ShouldFail(string step)
    {
        var command = ValidCommand() with { Instructions = ["Lie on the bench.", step] };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Instructions[1]");
    }

    [Fact]
    [Trait("Exercise", "Instructions")]
    public void WhenAnInstructionIsTooLong_ShouldFail()
    {
        var command = ValidCommand() with { Instructions = [new string('a', 301)] };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Instructions[0]");
    }

    [Fact]
    [Trait("Exercise", "Tips")]
    public void WhenThereAreTooManyTips_ShouldFail()
    {
        var tips = Enumerable.Range(1, ExerciseDetailsValidator.MaxTips + 1)
            .Select(i => $"Tip number {i}")
            .ToList();
        var command = ValidCommand() with { Tips = tips };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Tips);
    }

    [Fact]
    [Trait("Exercise", "Tips")]
    public void WhenATipIsTooLong_ShouldFail()
    {
        var command = ValidCommand() with { Tips = [new string('a', 201)] };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Tips[0]");
    }

    [Fact]
    [Trait("Exercise", "Details")]
    public async Task CreateValidator_IncludesTheDetailsRules()
    {
        var repository = new Mock<IExerciseRepository>();
        var validator = new CreateExerciseCommandValidator(repository.Object);
        var command = ValidCommand() with { Category = default };

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Category);
    }

    [Fact]
    [Trait("Exercise", "Details")]
    public async Task UpdateValidator_IncludesTheDetailsRules()
    {
        var repository = new Mock<IExerciseRepository>();
        var validator = new UpdateExerciseCommandValidator(repository.Object);
        var command = new UpdateExerciseCommand(
            ExerciseId: Guid.NewGuid(),
            Name: "Pull Ups",
            Description: null,
            PrimaryMuscleGroup: MuscleGroup.Back,
            Category: ExerciseCategory.Strength,
            SecondaryMuscleGroups: [MuscleGroup.Back]);

        var result = await validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.SecondaryMuscleGroups);
    }
}
