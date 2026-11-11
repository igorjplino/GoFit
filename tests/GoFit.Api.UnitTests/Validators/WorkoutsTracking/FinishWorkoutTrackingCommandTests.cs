using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutsTracking;
public class FinishWorkoutTrackingCommandTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly FinishWorkoutTrackingCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;

    public FinishWorkoutTrackingCommandTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();

        _validator = new FinishWorkoutTrackingCommandValidator(
            _workoutTrackingRepositoryMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingAlreadyFinished_ShouldFail()
    {
        var trackingId = SetupTracking(new WorkoutTracking { AthleteId = AthleteId, EndWorkoutDate = DateTime.UtcNow });

        var result = await _validator.TestValidateAsync(new FinishWorkoutTrackingCommand(trackingId));

        result.ShouldHaveValidationErrorFor(x => x.WorkoutsTrackingId)
            .WithErrorMessage("This workout has already been finished.");
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingAlreadyCancelled_ShouldFail()
    {
        var trackingId = SetupTracking(new WorkoutTracking { AthleteId = AthleteId, CancelledDate = DateTime.UtcNow });

        var result = await _validator.TestValidateAsync(new FinishWorkoutTrackingCommand(trackingId));

        result.ShouldHaveValidationErrorFor(x => x.WorkoutsTrackingId);
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingIsInProgress_ShouldNotFail()
    {
        var trackingId = SetupTracking(new WorkoutTracking { AthleteId = AthleteId });

        var result = await _validator.TestValidateAsync(new FinishWorkoutTrackingCommand(trackingId));

        result.ShouldNotHaveAnyValidationErrors();
    }

    private Guid SetupTracking(WorkoutTracking tracking)
    {
        tracking.Id = Guid.NewGuid();

        _workoutTrackingRepositoryMock.Setup(x => x.GetAsync(tracking.Id)).ReturnsAsync(tracking);

        return tracking.Id;
    }
}
