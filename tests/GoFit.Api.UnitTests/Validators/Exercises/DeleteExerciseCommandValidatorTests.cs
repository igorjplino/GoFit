using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.Exercises.Commands;
using GoFit.Application.EntitiesActions.Exercises.Validators;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.Exercises;

public class DeleteExerciseCommandValidatorTests
{
    private static readonly Guid ExerciseId = Guid.NewGuid();

    private readonly DeleteExerciseCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IExerciseRepository> _exerciseRepositoryMock;

    public DeleteExerciseCommandValidatorTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _exerciseRepositoryMock = _mockRepository.Create<IExerciseRepository>();

        _validator = new DeleteExerciseCommandValidator(_exerciseRepositoryMock.Object);
    }

    [Fact]
    [Trait("Exercise", "Delete")]
    public async Task WhenExerciseDoesNotExist_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(new DeleteExerciseCommand(ExerciseId));

        result.ShouldHaveValidationErrorFor(x => x.ExerciseId);
    }

    [Fact]
    [Trait("Exercise", "Delete")]
    public async Task WhenExerciseIsUsedInWorkouts_ShouldFail()
    {
        SetupExercise(usedInWorkouts: true);

        var result = await _validator.TestValidateAsync(new DeleteExerciseCommand(ExerciseId));

        result.ShouldHaveValidationErrorFor(x => x.ExerciseId)
            .WithErrorMessage("This exercise is used in athletes' workouts and can't be deleted.");
    }

    [Fact]
    [Trait("Exercise", "Delete")]
    public async Task WhenExerciseIsNotUsed_ShouldNotFail()
    {
        SetupExercise(usedInWorkouts: false);

        var result = await _validator.TestValidateAsync(new DeleteExerciseCommand(ExerciseId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    private void SetupExercise(bool usedInWorkouts)
    {
        _exerciseRepositoryMock
            .Setup(x => x.GetAsync(ExerciseId))
            .ReturnsAsync(new Exercise { Id = ExerciseId, Name = "Squat" });

        _exerciseRepositoryMock
            .Setup(x => x.IsUsedInWorkoutsAsync(ExerciseId))
            .ReturnsAsync(usedInWorkouts);
    }
}
