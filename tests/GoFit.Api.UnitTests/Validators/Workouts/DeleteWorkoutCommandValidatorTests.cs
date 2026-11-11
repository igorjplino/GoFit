using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Application.EntitiesActions.Workouts.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.Workouts;

// Only the caller's active tracking can block the delete; finished and cancelled ones never do.
public class DeleteWorkoutCommandValidatorTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();
    private static readonly Guid WorkoutId = Guid.NewGuid();

    private readonly DeleteWorkoutCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public DeleteWorkoutCommandValidatorTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _validator = new DeleteWorkoutCommandValidator(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("Workout", "Delete")]
    public async Task WhenTheWorkoutIsInProgress_ShouldFail()
    {
        SetupActiveTracking(workoutId: WorkoutId);

        var result = await _validator.TestValidateAsync(new DeleteWorkoutCommand(WorkoutId));

        result.ShouldHaveValidationErrorFor(x => x.WorkoutId);
    }

    [Fact]
    [Trait("Workout", "Delete")]
    public async Task WhenAnotherWorkoutIsInProgress_ShouldNotFail()
    {
        SetupActiveTracking(workoutId: Guid.NewGuid());

        var result = await _validator.TestValidateAsync(new DeleteWorkoutCommand(WorkoutId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("Workout", "Delete")]
    public async Task WhenNoWorkoutIsInProgress_ShouldNotFail()
    {
        var result = await _validator.TestValidateAsync(new DeleteWorkoutCommand(WorkoutId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("Workout", "Delete")]
    public async Task WhenTheCallerHasNoAthlete_ShouldNotFail()
    {
        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var result = await _validator.TestValidateAsync(new DeleteWorkoutCommand(WorkoutId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    private void SetupActiveTracking(Guid workoutId)
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.GetActiveByAthleteIdAsync(AthleteId))
            .ReturnsAsync(new WorkoutTracking { Id = Guid.NewGuid(), AthleteId = AthleteId, WorkoutId = workoutId });
    }
}
