using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutsTracking;
public class UpdateWorkoutSetCommandTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly UpdateWorkoutSetCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;

    public UpdateWorkoutSetCommandTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();

        _validator = new UpdateWorkoutSetCommandValidator(
            _workoutTrackingRepositoryMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public async Task WhenNoSetHasTheOrder_ShouldFail()
    {
        var tracking = SetupTracking(loggedSets: 2);

        var command = new UpdateWorkoutSetCommand(tracking.Id, Order: 2, Repetitions: 10, Weight: 20);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Order);
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public async Task WhenRepetitionsIsZero_ShouldFail()
    {
        var tracking = SetupTracking(loggedSets: 2);

        var command = new UpdateWorkoutSetCommand(tracking.Id, Order: 0, Repetitions: 0, Weight: 20);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Repetitions);
    }

    [Fact]
    [Trait("WorkoutTracking", "Lifecycle")]
    public async Task WhenTrackingAlreadyCancelled_ShouldFail()
    {
        var tracking = SetupTracking(loggedSets: 2, cancelledDate: DateTime.UtcNow);

        var command = new UpdateWorkoutSetCommand(tracking.Id, Order: 0, Repetitions: 10, Weight: 20);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.WorkoutsTrackingId);
        result.ShouldNotHaveValidationErrorFor(x => x.Order);
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public async Task WhenSetExistsAndTrackingIsInProgress_ShouldNotFail()
    {
        var tracking = SetupTracking(loggedSets: 2);

        var command = new UpdateWorkoutSetCommand(tracking.Id, Order: 1, Repetitions: 12, Weight: 25);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    private WorkoutTracking SetupTracking(int loggedSets, DateTime? cancelledDate = null)
    {
        var tracking = new WorkoutTracking
        {
            Id = Guid.NewGuid(),
            AthleteId = AthleteId,
            CancelledDate = cancelledDate,
            Sets = Enumerable.Range(0, loggedSets)
                .Select(order => new WorkoutSetTracking { Order = order, Repetitions = 10, Weight = 20 })
                .ToList()
        };

        _workoutTrackingRepositoryMock.Setup(x => x.GetAsync(tracking.Id)).ReturnsAsync(tracking);
        _workoutTrackingRepositoryMock.Setup(x => x.GetWithSetsAsync(tracking.Id)).ReturnsAsync(tracking);

        return tracking;
    }
}
