using FluentValidation.TestHelper;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.Validators.WorkoutsTracking;

// Workout ownership is authorization - see StartWorkoutTrackingAuthorizerTests.
public class StartWorkoutTrackingCommandTests
{
    private const string LoremOver300Chars =
        "Lorem ipsum dolor sit amet consectetur adipisicing elit. Aut odio tempore maxime quia. Repellendus "
        + "totam quae amet ducimus nostrum, error odio vero laborum consequatur quisquam repellat. Quis "
        + "voluptatibus ullam assumenda adipisci ipsam itaque? Distinctio saepe reiciendis vel eum, deleniti "
        + "quisquam perferendis voluptatibus temporibus laudantium maiores eos, ab aperiam qui officiis odio.";

    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly StartWorkoutTrackingCommandValidator _validator;

    private readonly MockRepository _mockRepository;
    private readonly Mock<IWorkoutRepository> _workoutRepositoryMock;
    private readonly Mock<IWorkoutTrackingRepository> _workoutTrackingRepositoryMock;
    private readonly Mock<ICurrentActor> _currentActorMock;

    public StartWorkoutTrackingCommandTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Loose);

        _workoutRepositoryMock = _mockRepository.Create<IWorkoutRepository>();
        _workoutTrackingRepositoryMock = _mockRepository.Create<IWorkoutTrackingRepository>();
        _currentActorMock = _mockRepository.Create<ICurrentActor>();

        _currentActorMock
            .Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        _validator = new StartWorkoutTrackingCommandValidator(
            _workoutRepositoryMock.Object,
            _workoutTrackingRepositoryMock.Object,
            _currentActorMock.Object);
    }

    [Fact]
    [Trait("WorkoutTracking", "Note")]
    public async Task WhenNoteIsFilledWithLessThan300Chars_ShouldNotFail()
    {
        var command = new StartWorkoutTrackingCommand(WorkoutId: Guid.NewGuid(), Note: "ab");

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Note);
    }

    [Fact]
    [Trait("WorkoutTracking", "Note")]
    public async Task WhenNoteIsFilledWithMoreThan300Chars_ShouldFail()
    {
        var command = new StartWorkoutTrackingCommand(WorkoutId: Guid.NewGuid(), Note: LoremOver300Chars);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Note);
    }

    [Fact]
    [Trait("WorkoutTracking", "Note")]
    public async Task WhenNoteIsNull_ShouldNotFail()
    {
        var command = new StartWorkoutTrackingCommand(WorkoutId: Guid.NewGuid(), Note: null);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Note);
    }

    [Fact]
    [Trait("WorkoutTracking", "ActiveWorkout")]
    public async Task WhenAthleteAlreadyHasAnActiveWorkout_ShouldFail()
    {
        _workoutTrackingRepositoryMock
            .Setup(x => x.GetActiveByAthleteIdAsync(AthleteId))
            .ReturnsAsync(new WorkoutTracking { Id = Guid.NewGuid() });

        var command = new StartWorkoutTrackingCommand(WorkoutId: Guid.NewGuid(), Note: null);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.WorkoutId);
    }

    [Fact]
    [Trait("WorkoutTracking", "ActiveWorkout")]
    public async Task WhenAthleteHasNoActiveWorkout_ShouldNotFail()
    {
        var workoutId = Guid.NewGuid();
        var workout = new Workout
        {
            Id = workoutId,
            WorkoutPlan = new WorkoutPlan { AthleteId = AthleteId }
        };

        _workoutRepositoryMock
            .Setup(x => x.GetAsync(workoutId))
            .ReturnsAsync(workout);

        var command = new StartWorkoutTrackingCommand(WorkoutId: workoutId, Note: null);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.WorkoutId);
    }
}
