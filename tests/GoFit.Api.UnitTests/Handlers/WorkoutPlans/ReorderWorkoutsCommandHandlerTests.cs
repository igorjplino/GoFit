using FluentValidation;
using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Handlers.WorkoutPlans;

public class ReorderWorkoutsCommandHandlerTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();
    private static readonly Guid WorkoutPlanId = Guid.NewGuid();
    private static readonly Guid PushId = Guid.NewGuid();
    private static readonly Guid PullId = Guid.NewGuid();
    private static readonly Guid LegsId = Guid.NewGuid();

    private readonly ReorderWorkoutsCommandHandler _handler;

    private readonly Mock<IWorkoutPlanRepository> _workoutPlanRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public ReorderWorkoutsCommandHandlerTests()
    {
        var mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutPlanRepositoryMock = mockRepository.Create<IWorkoutPlanRepository>();
        _currentActorMock = mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);
        _workoutPlanRepositoryMock
            .Setup(x => x.GetAsync(WorkoutPlanId))
            .ReturnsAsync(new WorkoutPlan { Id = WorkoutPlanId, AthleteId = AthleteId });
        _workoutPlanRepositoryMock
            .Setup(x => x.ListWorkoutIdsAsync(WorkoutPlanId))
            .ReturnsAsync([PushId, PullId, LegsId]);

        _handler = new ReorderWorkoutsCommandHandler(_workoutPlanRepositoryMock.Object, _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenEveryWorkoutIsListed_ShouldSaveTheNewOrder()
    {
        var result = await _handler.Handle(
            new ReorderWorkoutsCommand(WorkoutPlanId, [LegsId, PushId, PullId]), CancellationToken.None);

        Assert.Equal(WorkoutPlanId, result.Match(id => id, _ => null));
        _workoutPlanRepositoryMock.Verify(
            x => x.ReorderWorkoutsAsync(
                WorkoutPlanId,
                It.Is<IReadOnlyList<Guid>>(ids => ids.SequenceEqual(new[] { LegsId, PushId, PullId }))),
            Times.Once);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenAWorkoutIsMissing_ShouldFailValidationWithoutSaving()
    {
        var result = await _handler.Handle(
            new ReorderWorkoutsCommand(WorkoutPlanId, [LegsId, PushId]), CancellationToken.None);

        AssertValidationFailureAndNothingSaved(result);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenAWorkoutFromAnotherPlanIsListed_ShouldFailValidationWithoutSaving()
    {
        var result = await _handler.Handle(
            new ReorderWorkoutsCommand(WorkoutPlanId, [LegsId, PushId, Guid.NewGuid()]), CancellationToken.None);

        AssertValidationFailureAndNothingSaved(result);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenThePlanBelongsToAnotherAthlete_ShouldAnswerNotFound()
    {
        _workoutPlanRepositoryMock
            .Setup(x => x.GetAsync(WorkoutPlanId))
            .ReturnsAsync(new WorkoutPlan { Id = WorkoutPlanId, AthleteId = Guid.NewGuid() });

        var result = await _handler.Handle(
            new ReorderWorkoutsCommand(WorkoutPlanId, [LegsId, PushId, PullId]), CancellationToken.None);

        Assert.Null(result.Match(id => id, _ => Guid.Empty));
        _workoutPlanRepositoryMock.Verify(
            x => x.ReorderWorkoutsAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyList<Guid>>()),
            Times.Never);
    }

    private void AssertValidationFailureAndNothingSaved(Result<Guid?> result)
    {
        Assert.True(result.IsError);
        Assert.IsType<ValidationException>(result.Match<Exception?>(_ => null, error => error));
        _workoutPlanRepositoryMock.Verify(
            x => x.ReorderWorkoutsAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyList<Guid>>()),
            Times.Never);
    }
}
