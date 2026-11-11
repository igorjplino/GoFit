using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.EntitiesActions.WorkoutPlans.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutPlans;

// Only the caller's active tracking can block the delete, and only when its workout belongs to this plan.
public class DeleteWorkoutPlanCommandValidatorTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();
    private static readonly Guid WorkoutPlanId = Guid.NewGuid();

    private readonly DeleteWorkoutPlanCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public DeleteWorkoutPlanCommandValidatorTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _validator = new DeleteWorkoutPlanCommandValidator(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutPlan", "Delete")]
    public async Task WhenAWorkoutFromThePlanIsInProgress_ShouldFail()
    {
        SetupActiveTracking(workoutPlanId: WorkoutPlanId);

        var result = await _validator.TestValidateAsync(new DeleteWorkoutPlanCommand(WorkoutPlanId));

        result.ShouldHaveValidationErrorFor(x => x.WorkoutPlanId);
    }

    [Fact]
    [Trait("WorkoutPlan", "Delete")]
    public async Task WhenAWorkoutFromAnotherPlanIsInProgress_ShouldNotFail()
    {
        SetupActiveTracking(workoutPlanId: Guid.NewGuid());

        var result = await _validator.TestValidateAsync(new DeleteWorkoutPlanCommand(WorkoutPlanId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("WorkoutPlan", "Delete")]
    public async Task WhenNoWorkoutIsInProgress_ShouldNotFail()
    {
        var result = await _validator.TestValidateAsync(new DeleteWorkoutPlanCommand(WorkoutPlanId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("WorkoutPlan", "Delete")]
    public async Task WhenTheCallerHasNoAthlete_ShouldNotFail()
    {
        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var result = await _validator.TestValidateAsync(new DeleteWorkoutPlanCommand(WorkoutPlanId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    private void SetupActiveTracking(Guid workoutPlanId)
    {
        var workout = new Workout { Id = Guid.NewGuid(), WorkoutPlanId = workoutPlanId };

        _workoutTrackingRepositoryMock
            .Setup(x => x.GetActiveByAthleteIdAsync(AthleteId))
            .ReturnsAsync(new WorkoutTracking
            {
                Id = Guid.NewGuid(),
                AthleteId = AthleteId,
                WorkoutId = workout.Id,
                Workout = workout
            });
    }
}
