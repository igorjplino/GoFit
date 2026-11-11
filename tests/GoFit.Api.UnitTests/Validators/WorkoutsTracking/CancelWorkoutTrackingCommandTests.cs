using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutsTracking;
public class CancelWorkoutTrackingCommandTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly CancelWorkoutTrackingCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;

    public CancelWorkoutTrackingCommandTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();

        _validator = new CancelWorkoutTrackingCommandValidator(
            _workoutTrackingRepositoryMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingAlreadyFinished_ShouldFail()
    {
        var trackingId = Guid.NewGuid();

        _workoutTrackingRepositoryMock
            .Setup(x => x.GetAsync(trackingId))
            .ReturnsAsync(new WorkoutTracking { Id = trackingId, AthleteId = AthleteId, EndWorkoutDate = DateTime.UtcNow });

        var command = new CancelWorkoutTrackingCommand(
            WorkoutsTrackingId: trackingId);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.WorkoutsTrackingId);
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingAlreadyCancelled_ShouldFail()
    {
        var trackingId = Guid.NewGuid();

        _workoutTrackingRepositoryMock
            .Setup(x => x.GetAsync(trackingId))
            .ReturnsAsync(new WorkoutTracking { Id = trackingId, AthleteId = AthleteId, CancelledDate = DateTime.UtcNow });

        var command = new CancelWorkoutTrackingCommand(
            WorkoutsTrackingId: trackingId);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.WorkoutsTrackingId);
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingIsInProgress_ShouldNotFail()
    {
        var trackingId = Guid.NewGuid();

        _workoutTrackingRepositoryMock
            .Setup(x => x.GetAsync(trackingId))
            .ReturnsAsync(new WorkoutTracking { Id = trackingId, AthleteId = AthleteId });

        var command = new CancelWorkoutTrackingCommand(
            WorkoutsTrackingId: trackingId);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.WorkoutsTrackingId);
    }
}
