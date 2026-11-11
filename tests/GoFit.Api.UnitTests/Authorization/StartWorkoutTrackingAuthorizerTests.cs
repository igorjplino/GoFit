using GoFit.Application.EntitiesActions.WorkoutsTracking.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Authorization;

public class StartWorkoutTrackingAuthorizerTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();
    private static readonly Guid WorkoutId = Guid.NewGuid();

    private readonly StartWorkoutTrackingAuthorizer _authorizer;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutRepository> _workoutRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public StartWorkoutTrackingAuthorizerTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutRepositoryMock = _mockRepository.Create<IWorkoutRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _authorizer = new StartWorkoutTrackingAuthorizer(
            _workoutRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Ownership")]
    public async Task WhenWorkoutBelongsToAnotherAthletePlan_ShouldForbid()
    {
        SetupWorkout(ownedBy: Guid.NewGuid());

        var result = await Authorize();

        Assert.False(result.IsAllowed);
        Assert.Equal("You do not have permission to start this workout.", result.Reason);
    }

    [Fact]
    [Trait("WorkoutTracking", "Ownership")]
    public async Task WhenWorkoutBelongsToTheCallerPlan_ShouldAllow()
    {
        SetupWorkout(ownedBy: AthleteId);

        var result = await Authorize();

        Assert.True(result.IsAllowed);
    }

    [Fact]
    [Trait("WorkoutTracking", "Ownership")]
    public async Task WhenWorkoutDoesNotExist_ShouldAllowSoTheValidatorReportsNotFound()
    {
        _workoutRepositoryMock
            .Setup(x => x.GetWithDetailsAsync(WorkoutId))
            .ReturnsAsync((Workout?)null);

        var result = await Authorize();

        Assert.True(result.IsAllowed);
    }

    private void SetupWorkout(Guid ownedBy)
        => _workoutRepositoryMock
            .Setup(x => x.GetWithDetailsAsync(WorkoutId))
            .ReturnsAsync(new Workout
            {
                Id = WorkoutId,
                WorkoutPlan = new WorkoutPlan { AthleteId = ownedBy }
            });

    private Task<Application.Common.Authorization.AuthorizationResult> Authorize()
        => _authorizer.AuthorizeAsync(new StartWorkoutTrackingCommand(WorkoutId, Note: null), CancellationToken.None);
}
