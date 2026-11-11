using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Handlers.WorkoutsTracking;

public class StartWorkoutTrackingCommandHandlerTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    [Fact]
    [Trait("WorkoutTracking", "Start")]
    public async Task WhenStarted_ShouldKeepTheWorkoutNameOnTheTracking()
    {
        var mockRepository = new MockRepository(MockBehavior.Loose);
        var workoutTrackingRepositoryMock = mockRepository.Create<IWorkoutTrackingRepository>();
        var workoutRepositoryMock = mockRepository.Create<IWorkoutRepository>();
        var currentActorMock = mockRepository.Create<ICurrentActor>();

        var workout = new Workout { Id = Guid.NewGuid(), Name = "Push day" };

        currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);
        workoutRepositoryMock
            .Setup(x => x.GetAsync(workout.Id))
            .ReturnsAsync(workout);

        var handler = new StartWorkoutCommandHandler(
            workoutTrackingRepositoryMock.Object,
            workoutRepositoryMock.Object,
            currentActorMock.Object);

        await handler.Handle(new StartWorkoutTrackingCommand(workout.Id, Note: null), CancellationToken.None);

        workoutTrackingRepositoryMock.Verify(
            x => x.CreateAsync(It.Is<WorkoutTracking>(t =>
                t.WorkoutId == workout.Id &&
                t.WorkoutName == "Push day" &&
                t.AthleteId == AthleteId)),
            Times.Once);
    }
}
