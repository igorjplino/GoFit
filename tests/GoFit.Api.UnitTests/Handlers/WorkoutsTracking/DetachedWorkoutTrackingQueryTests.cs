using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Handlers.WorkoutsTracking;

/// <summary>A tracking whose planned workout was deleted still reads back, named from its own snapshot.</summary>
public class DetachedWorkoutTrackingQueryTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    private readonly WorkoutTracking _detachedTracking = new()
    {
        Id = Guid.NewGuid(),
        AthleteId = AthleteId,
        WorkoutId = null,
        Workout = null,
        WorkoutName = "Leg day",
        StartWorkoutDate = DateTime.UtcNow.AddHours(-1),
        EndWorkoutDate = DateTime.UtcNow,
        Sets = [new WorkoutSetTracking { Id = Guid.NewGuid(), Order = 0, Repetitions = 8, Weight = 100 }]
    };

    public DetachedWorkoutTrackingQueryTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);
    }

    [Fact]
    [Trait("WorkoutTracking", "History")]
    public async Task GetById_WhenWorkoutWasDeleted_ShouldMapWithoutTheWorkout()
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.GetWithSetsAsync(_detachedTracking.Id))
            .ReturnsAsync(_detachedTracking);

        var handler = new GetWorkoutTrackingByIdQueryHandler(_workoutTrackingRepositoryMock.Object, _currentActorMock.Object);

        var result = await handler.Handle(new GetWorkoutTrackingByIdQuery(_detachedTracking.Id), CancellationToken.None);

        var dto = result.Match(value => value, error => throw error);
        Assert.NotNull(dto);
        Assert.Null(dto.WorkoutId);
        Assert.Null(dto.Workout);
        Assert.Equal("Leg day", dto.WorkoutName);
        Assert.Single(dto.Sets);
    }

    [Fact]
    [Trait("WorkoutTracking", "History")]
    public async Task History_WhenWorkoutWasDeleted_ShouldKeepTheSessionWithItsName()
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.ListHistoryPageByAthleteIdAsync(AthleteId, WorkoutHistoryStatus.All, 0, 10))
            .ReturnsAsync(([_detachedTracking], 1));

        var handler = new ListWorkoutTrackingHistoryByAthleteQueryHandler(_workoutTrackingRepositoryMock.Object, _currentActorMock.Object);

        var result = await handler.Handle(new ListWorkoutTrackingHistoryByAthleteQuery(), CancellationToken.None);

        WorkoutHistoryPageDto history = result.Match(value => value, error => throw error);
        var summary = Assert.Single(history.Items);
        Assert.Null(summary.WorkoutId);
        Assert.Equal("Leg day", summary.WorkoutName);
        Assert.Equal(1, summary.SetCount);
    }
}
