using FluentValidation;
using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.EntitiesActions.WorkoutPlans.Dtos;
using GoFit.Application.EntitiesActions.WorkoutPlans.Validators;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Application.EntitiesActions.Workouts.Validators;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutsTracking;

// Any workout in progress locks creating and editing workout plans and workouts.
public class NoWorkoutInProgressValidatorTests
{
    private const string PropertyName = "WorkoutTracking";

    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public NoWorkoutInProgressValidatorTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task WhenAWorkoutIsInProgress_ShouldFail()
    {
        SetupActiveTracking();

        var result = await NewValidator<object>().TestValidateAsync(new object());

        result.ShouldHaveValidationErrorFor(PropertyName)
            .WithErrorMessage(NoWorkoutInProgressValidator<object>.Message);
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task WhenNoWorkoutIsInProgress_ShouldNotFail()
    {
        var result = await NewValidator<object>().TestValidateAsync(new object());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task WhenTheCallerHasNoAthlete_ShouldNotFail()
    {
        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var result = await NewValidator<object>().TestValidateAsync(new object());

        result.ShouldNotHaveAnyValidationErrors();
    }

    // The commands that include the rule.

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task CreateWorkoutPlan_WhenAWorkoutIsInProgress_ShouldFail()
    {
        SetupActiveTracking();

        var validator = new CreateWorkoutPlanCommandValidator(
            _mockRepository.Create<IExerciseRepository>().Object,
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);

        var result = await validator.TestValidateAsync(
            new CreateWorkoutPlanCommand("Push Pull Legs", null, Enumerable.Empty<WorkoutDto>()));

        result.ShouldHaveValidationErrorFor(PropertyName);
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task UpdateWorkoutPlan_WhenAWorkoutIsInProgress_ShouldFail()
    {
        SetupActiveTracking();

        var validator = new UpdateWorkoutPlanCommandValidator(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);

        var result = await validator.TestValidateAsync(
            new UpdateWorkoutPlanCommand(Guid.NewGuid(), "Push Pull Legs", null));

        result.ShouldHaveValidationErrorFor(PropertyName);
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task UpdateWorkoutPlan_WhenNoWorkoutIsInProgress_ShouldNotFail()
    {
        var validator = new UpdateWorkoutPlanCommandValidator(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);

        var result = await validator.TestValidateAsync(
            new UpdateWorkoutPlanCommand(Guid.NewGuid(), "Push Pull Legs", null));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task CreateWorkout_WhenAWorkoutIsInProgress_ShouldFail()
    {
        SetupActiveTracking();

        var validator = new CreateWorkoutCommandValidator(
            _mockRepository.Create<IWorkoutPlanRepository>().Object,
            _currentActorMock.Object,
            _mockRepository.Create<IExerciseRepository>().Object,
            _workoutTrackingRepositoryMock.Object);

        var result = await validator.TestValidateAsync(
            new CreateWorkoutCommand(Guid.NewGuid(), "Leg Day", null, Enumerable.Empty<WorkoutExerciseDto>()));

        result.ShouldHaveValidationErrorFor(PropertyName);
    }

    [Fact]
    [Trait("WorkoutTracking", "NoWorkoutInProgress")]
    public async Task UpdateWorkout_WhenAWorkoutIsInProgress_ShouldFail()
    {
        SetupActiveTracking();

        var validator = new UpdateWorkoutCommandValidator(
            _mockRepository.Create<IExerciseRepository>().Object,
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);

        var result = await validator.TestValidateAsync(
            new UpdateWorkoutCommand(Guid.NewGuid(), "Leg Day", null, Enumerable.Empty<WorkoutExerciseDto>()));

        result.ShouldHaveValidationErrorFor(PropertyName);
    }

    private NoWorkoutInProgressValidator<T> NewValidator<T>()
        => new(_workoutTrackingRepositoryMock.Object, _currentActorMock.Object);

    private void SetupActiveTracking()
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.GetActiveByAthleteIdAsync(AthleteId))
            .ReturnsAsync(new WorkoutTracking { Id = Guid.NewGuid(), AthleteId = AthleteId, WorkoutId = Guid.NewGuid() });
    }
}
