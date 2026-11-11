using GoFit.Application.EntitiesActions.WorkoutsTracking.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Authorization;

public class WorkoutTrackingOwnershipAuthorizerTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();
    private static readonly Guid TrackingId = Guid.NewGuid();

    private readonly WorkoutTrackingOwnershipAuthorizer<CancelWorkoutTrackingCommand> _authorizer;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public WorkoutTrackingOwnershipAuthorizerTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _authorizer = new WorkoutTrackingOwnershipAuthorizer<CancelWorkoutTrackingCommand>(
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Ownership")]
    public async Task WhenTrackingBelongsToAnotherAthlete_ShouldForbid()
    {
        SetupTracking(ownedBy: Guid.NewGuid());

        var result = await Authorize();

        Assert.False(result.IsAllowed);
        Assert.Equal("You do not have permission to modify this workout tracking.", result.Reason);
    }

    [Fact]
    [Trait("WorkoutTracking", "Ownership")]
    public async Task WhenTrackingBelongsToTheCaller_ShouldAllow()
    {
        SetupTracking(ownedBy: AthleteId);

        var result = await Authorize();

        Assert.True(result.IsAllowed);
    }

    [Fact]
    [Trait("WorkoutTracking", "Ownership")]
    public async Task WhenTrackingDoesNotExist_ShouldAllowSoTheValidatorReportsNotFound()
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.GetAsync(TrackingId))
            .ReturnsAsync((WorkoutTracking?)null);

        var result = await Authorize();

        // Forbidding here would answer 403 for a made-up id and confirm which ids are real.
        Assert.True(result.IsAllowed);
    }

    private void SetupTracking(Guid ownedBy)
        => _workoutTrackingRepositoryMock
            .Setup(x => x.GetAsync(TrackingId))
            .ReturnsAsync(new WorkoutTracking { Id = TrackingId, AthleteId = ownedBy });

    private Task<Application.Common.Authorization.AuthorizationResult> Authorize()
        => _authorizer.AuthorizeAsync(new CancelWorkoutTrackingCommand(TrackingId), CancellationToken.None);
}
