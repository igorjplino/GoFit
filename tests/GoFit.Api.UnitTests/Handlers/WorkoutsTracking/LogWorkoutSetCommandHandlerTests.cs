using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Handlers.WorkoutsTracking;
public class LogWorkoutSetCommandHandlerTests
{
    private static readonly Guid TrackingId = Guid.NewGuid();
    private static readonly Guid WorkoutId = Guid.NewGuid();
    private static readonly Exercise BenchPress = new() { Id = Guid.NewGuid(), Name = "Bench press" };
    private static readonly Exercise Squat = new() { Id = Guid.NewGuid(), Name = "Squat" };

    private readonly LogWorkoutSetCommandHandler _handler;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutSetTrackingRepository> _workoutSetTrackingRepositoryMock;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<IWorkoutRepository> _workoutRepositoryMock;

    public LogWorkoutSetCommandHandlerTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutSetTrackingRepositoryMock = _mockRepository.Create<IWorkoutSetTrackingRepository>();
        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _workoutRepositoryMock = _mockRepository.Create<IWorkoutRepository>();

        _handler = new LogWorkoutSetCommandHandler(
            _workoutSetTrackingRepositoryMock.Object,
            _workoutTrackingRepositoryMock.Object,
            _workoutRepositoryMock.Object);

        SetupWorkout();
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public async Task WhenSetIsLogged_ShouldTakeThePositionAfterTheLastSet()
    {
        SetupTracking(loggedSets: 2);

        await _handler.Handle(new LogWorkoutSetCommand(TrackingId, Repetitions: 8, Weight: 42.5f), CancellationToken.None);

        _workoutSetTrackingRepositoryMock.Verify(
            x => x.CreateAsync(It.Is<WorkoutSetTracking>(set =>
                set.WorkoutTrackingId == TrackingId
                && set.Order == 2
                && set.Repetitions == 8
                && set.Weight == 42.5f)),
            Times.Once);
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public async Task WhenFirstSetIsLogged_ShouldTakePositionZero()
    {
        SetupTracking(loggedSets: 0);

        await _handler.Handle(new LogWorkoutSetCommand(TrackingId, Repetitions: 5, Weight: 0), CancellationToken.None);

        _workoutSetTrackingRepositoryMock.Verify(
            x => x.CreateAsync(It.Is<WorkoutSetTracking>(set => set.Order == 0)),
            Times.Once);
    }

    [Theory]
    [Trait("WorkoutTracking", "Sets")]
    [InlineData(0, "Bench press")]
    [InlineData(1, "Bench press")]
    [InlineData(2, "Squat")]
    public async Task WhenSetIsLogged_ShouldRecordTheExerciseOfThePlannedSetAtItsPosition(int loggedSets, string expectedName)
    {
        SetupTracking(loggedSets);
        var expectedId = expectedName == BenchPress.Name ? BenchPress.Id : Squat.Id;

        await _handler.Handle(new LogWorkoutSetCommand(TrackingId, Repetitions: 8, Weight: 20), CancellationToken.None);

        _workoutSetTrackingRepositoryMock.Verify(
            x => x.CreateAsync(It.Is<WorkoutSetTracking>(set =>
                set.ExerciseId == expectedId
                && set.ExerciseName == expectedName)),
            Times.Once);
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public async Task WhenSetIsLogged_ShouldReturnTheStoredTracking()
    {
        SetupTracking(loggedSets: 1);

        var result = await _handler.Handle(new LogWorkoutSetCommand(TrackingId, Repetitions: 8, Weight: 20), CancellationToken.None);

        WorkoutTrackingDto dto = result.Match(succ => succ, fail => throw fail);

        Assert.Equal(TrackingId, dto.Id);
        Assert.Equal(new[] { 0 }, dto.Sets.Select(o => o.Order));
    }

    // Bench press (2 sets) then squat (1 set). The collections are stored out of order on purpose:
    // positions follow Order, not the order rows come back in.
    private void SetupWorkout()
    {
        var squat = new WorkoutExercise
        {
            Order = 1,
            ExerciseId = Squat.Id,
            Exercise = Squat,
            Sets = [new WorkoutSet { Order = 0 }]
        };
        var benchPress = new WorkoutExercise
        {
            Order = 0,
            ExerciseId = BenchPress.Id,
            Exercise = BenchPress,
            Sets = [new WorkoutSet { Order = 1 }, new WorkoutSet { Order = 0 }]
        };

        _workoutRepositoryMock
            .Setup(x => x.GetWithDetailsAsync(WorkoutId))
            .ReturnsAsync(new Workout { Id = WorkoutId, Name = "Full body", WorkoutExercises = [squat, benchPress] });
    }

    // The response is read back after the write, so the mocked re-read is what the handler maps.
    private void SetupTracking(int loggedSets)
    {
        var sets = Enumerable.Range(0, loggedSets)
            .Select(order => new WorkoutSetTracking { Id = Guid.NewGuid(), Order = order, Repetitions = 10, Weight = 20 })
            .ToList();

        _workoutTrackingRepositoryMock
            .Setup(x => x.GetWithSetsAsync(TrackingId))
            .ReturnsAsync(new WorkoutTracking
            {
                Id = TrackingId,
                WorkoutId = WorkoutId,
                WorkoutName = "Full body",
                Sets = sets
            });
    }
}
