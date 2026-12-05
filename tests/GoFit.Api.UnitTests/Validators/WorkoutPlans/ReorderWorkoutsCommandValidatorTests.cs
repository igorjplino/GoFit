using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.EntitiesActions.WorkoutPlans.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutPlans;

public class ReorderWorkoutsCommandValidatorTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();
    private static readonly Guid WorkoutPlanId = Guid.NewGuid();

    private readonly ReorderWorkoutsCommandValidator _validator;

    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;

    public ReorderWorkoutsCommandValidatorTests()
    {
        var mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutTrackingRepositoryMock = mockRepository.Create<IWorkoutTrackingRepository>();
        var currentActorMock = mockRepository.Create<ICurrentActor>();

        currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _validator = new ReorderWorkoutsCommandValidator(_workoutTrackingRepositoryMock.Object, currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenEveryIdIsDistinct_ShouldNotFail()
    {
        var result = await _validator.TestValidateAsync(
            new ReorderWorkoutsCommand(WorkoutPlanId, [Guid.NewGuid(), Guid.NewGuid()]));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenNoIdIsSent_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(new ReorderWorkoutsCommand(WorkoutPlanId, []));

        result.ShouldHaveValidationErrorFor(x => x.WorkoutIds);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenAnIdIsRepeated_ShouldFail()
    {
        var pushId = Guid.NewGuid();

        var result = await _validator.TestValidateAsync(
            new ReorderWorkoutsCommand(WorkoutPlanId, [pushId, Guid.NewGuid(), pushId]));

        result.ShouldHaveValidationErrorFor(x => x.WorkoutIds)
            .WithErrorMessage(ReorderWorkoutsCommandValidator.DuplicateWorkoutMessage);
    }

    [Fact]
    [Trait("WorkoutPlan", "Reorder")]
    public async Task WhenAWorkoutIsInProgress_ShouldFail()
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.GetActiveByAthleteIdAsync(AthleteId))
            .ReturnsAsync(new WorkoutTracking { Id = Guid.NewGuid(), AthleteId = AthleteId, WorkoutId = Guid.NewGuid() });

        var result = await _validator.TestValidateAsync(
            new ReorderWorkoutsCommand(WorkoutPlanId, [Guid.NewGuid(), Guid.NewGuid()]));

        result.ShouldHaveValidationErrorFor("WorkoutTracking");
    }
}
