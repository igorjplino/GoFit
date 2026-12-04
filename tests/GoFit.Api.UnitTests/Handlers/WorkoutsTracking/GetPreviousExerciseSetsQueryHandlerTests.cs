using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Handlers.WorkoutsTracking;

public class GetPreviousExerciseSetsQueryHandlerTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;
    private readonly GetPreviousExerciseSetsQueryHandler _handler;

    public GetPreviousExerciseSetsQueryHandlerTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _handler = new GetPreviousExerciseSetsQueryHandler(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Previous")]
    public async Task ShouldAskForTheCallersHistoryOfTheDistinctExercisesBeforeTheCutOff()
    {
        var bench = Guid.NewGuid();
        var dips = Guid.NewGuid();
        var before = DateTime.UtcNow;

        _workoutTrackingRepositoryMock
            .Setup(x => x.ListLatestSetsByExerciseAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<DateTime>()))
            .ReturnsAsync([]);

        await _handler.Handle(new GetPreviousExerciseSetsQuery([bench, dips, bench], before), CancellationToken.None);

        _workoutTrackingRepositoryMock.Verify(x => x.ListLatestSetsByExerciseAsync(
            AthleteId,
            It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 2 && ids.Contains(bench) && ids.Contains(dips)),
            before), Times.Once);
    }

    [Fact]
    [Trait("WorkoutTracking", "Previous")]
    public async Task ShouldGroupTheSetsPerExercise_InLoggedOrder()
    {
        var bench = Guid.NewGuid();
        var dips = Guid.NewGuid();
        var monday = NewFinishedTracking(new DateTime(2026, 11, 30, 18, 0, 0, DateTimeKind.Utc));
        var thursday = NewFinishedTracking(new DateTime(2026, 12, 3, 18, 0, 0, DateTimeKind.Utc));

        _workoutTrackingRepositoryMock
            .Setup(x => x.ListLatestSetsByExerciseAsync(AthleteId, It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<DateTime>()))
            .ReturnsAsync([
                NewSet(monday, bench, order: 2, reps: 10, weight: 55),
                NewSet(thursday, dips, order: 0, reps: 12, weight: 0),
                NewSet(monday, bench, order: 0, reps: 8, weight: 60),
                NewSet(monday, bench, order: 1, reps: 8, weight: 60)
            ]);

        var result = await _handler.Handle(new GetPreviousExerciseSetsQuery([bench, dips], DateTime.UtcNow), CancellationToken.None);

        var previous = result.Match(value => value, error => throw error);
        Assert.Equal(2, previous.Count);

        var benchPrevious = Assert.Single(previous, p => p.ExerciseId == bench);
        Assert.Equal(monday.Id, benchPrevious.WorkoutTrackingId);
        Assert.Equal(monday.StartWorkoutDate, benchPrevious.PerformedDate);
        Assert.Equal([60f, 60f, 55f], benchPrevious.Sets.Select(s => s.Weight));
        Assert.Equal([8, 8, 10], benchPrevious.Sets.Select(s => s.Repetitions));

        var dipsPrevious = Assert.Single(previous, p => p.ExerciseId == dips);
        Assert.Equal(thursday.Id, dipsPrevious.WorkoutTrackingId);
        Assert.Equal(12, Assert.Single(dipsPrevious.Sets).Repetitions);
    }

    [Fact]
    [Trait("WorkoutTracking", "Previous")]
    public async Task WhenTheCallerHasNoAthlete_ShouldReturnNothing()
    {
        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var result = await _handler.Handle(new GetPreviousExerciseSetsQuery([Guid.NewGuid()], DateTime.UtcNow), CancellationToken.None);

        Assert.Empty(result.Match(value => value, error => throw error));
        _workoutTrackingRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    [Trait("WorkoutTracking", "Previous")]
    public async Task WhenNoExercisesAreAsked_ShouldReturnNothing_WithoutReadingHistory()
    {
        var result = await _handler.Handle(new GetPreviousExerciseSetsQuery([], DateTime.UtcNow), CancellationToken.None);

        Assert.Empty(result.Match(value => value, error => throw error));
        _workoutTrackingRepositoryMock.VerifyNoOtherCalls();
    }

    private static WorkoutTracking NewFinishedTracking(DateTime start) => new()
    {
        Id = Guid.NewGuid(),
        AthleteId = AthleteId,
        WorkoutName = "Push day",
        StartWorkoutDate = start,
        EndWorkoutDate = start.AddHours(1),
        Sets = []
    };

    private static WorkoutSetTracking NewSet(WorkoutTracking tracking, Guid exerciseId, int order, int reps, float weight) => new()
    {
        Id = Guid.NewGuid(),
        WorkoutTrackingId = tracking.Id,
        WorkoutTracking = tracking,
        ExerciseId = exerciseId,
        ExerciseName = "Exercise",
        Order = order,
        Repetitions = reps,
        Weight = weight
    };
}
