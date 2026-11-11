using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Handlers.WorkoutsTracking;

public class ListWorkoutTrackingHistoryByAthleteQueryHandlerTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;
    private readonly ListWorkoutTrackingHistoryByAthleteQueryHandler _handler;

    public ListWorkoutTrackingHistoryByAthleteQueryHandlerTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _handler = new ListWorkoutTrackingHistoryByAthleteQueryHandler(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "History")]
    public async Task ShouldAskForThePageWindowAndStatus_AndReturnTheTotalsAndCounts()
    {
        var tracking = NewFinishedTracking();

        _workoutTrackingRepositoryMock
            .Setup(x => x.ListHistoryPageByAthleteIdAsync(AthleteId, WorkoutHistoryStatus.Cancelled, 10, 5))
            .ReturnsAsync(([tracking], 11));
        _workoutTrackingRepositoryMock
            .Setup(x => x.CountHistoryByAthleteIdAsync(AthleteId))
            .ReturnsAsync((7, 11));

        var query = new ListWorkoutTrackingHistoryByAthleteQuery { PageNumber = 3, PageSize = 5, Status = WorkoutHistoryStatus.Cancelled };

        var result = await _handler.Handle(query, CancellationToken.None);

        var page = result.Match(value => value, error => throw error);
        Assert.Equal(3, page.PageNumber);
        Assert.Equal(5, page.PageSize);
        Assert.Equal(11, page.Total);
        Assert.Equal(7, page.CompletedCount);
        Assert.Equal(11, page.CancelledCount);
        Assert.Equal(tracking.Id, Assert.Single(page.Items).Id);
    }

    [Fact]
    [Trait("WorkoutTracking", "History")]
    public async Task WhenTheCallerHasNoAthlete_ShouldReturnAnEmptyPage()
    {
        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var result = await _handler.Handle(new ListWorkoutTrackingHistoryByAthleteQuery(), CancellationToken.None);

        var page = result.Match(value => value, error => throw error);
        Assert.Empty(page.Items);
        Assert.Equal(0, page.Total);
        _workoutTrackingRepositoryMock.VerifyNoOtherCalls();
    }

    [Theory]
    [Trait("WorkoutTracking", "History")]
    [InlineData(0, 10, 1, 10)]
    [InlineData(-2, 10, 1, 10)]
    [InlineData(1, 0, 1, 1)]
    [InlineData(1, 500, 1, 50)]
    public void PagingValues_ShouldBeClampedIntoRange(int pageNumber, int pageSize, int expectedPageNumber, int expectedPageSize)
    {
        var query = new ListWorkoutTrackingHistoryByAthleteQuery { PageNumber = pageNumber, PageSize = pageSize };

        Assert.Equal(expectedPageNumber, query.PageNumber);
        Assert.Equal(expectedPageSize, query.PageSize);
        Assert.True(query.Skip >= 0);
    }

    private static WorkoutTracking NewFinishedTracking() => new()
    {
        Id = Guid.NewGuid(),
        AthleteId = AthleteId,
        WorkoutName = "Push day",
        StartWorkoutDate = DateTime.UtcNow.AddHours(-1),
        CancelledDate = DateTime.UtcNow,
        Sets = []
    };
}
