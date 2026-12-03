using FluentValidation;
using GoFit.Application.EntitiesActions.WorkoutPlans.Validators;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.Workouts.Validators;
public class CreateWorkoutCommandValidator : AbstractValidator<CreateWorkoutCommand>
{
    private readonly IWorkoutPlanRepository _workoutPlanRepository;
    private readonly ICurrentActor _currentActor;

    public CreateWorkoutCommandValidator(
        IWorkoutPlanRepository workoutPlanRepository,
        ICurrentActor currentActor,
        IExerciseRepository exerciseRepository,
        IWorkoutTrackingRepository workoutTrackingRepository)
    {
        _workoutPlanRepository = workoutPlanRepository;
        _currentActor = currentActor;

        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(BelongToCallingAthlete).WithMessage("Workout plan not found.");

        Include(new NoWorkoutInProgressValidator<CreateWorkoutCommand>(workoutTrackingRepository, currentActor));

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        When(x => x.Description is not null, () =>
        {
            RuleFor(x => x.Description)
                .MinimumLength(3)
                .MaximumLength(300);
        });

        RuleFor(x => x.WorkoutExercises)
            .NotEmpty();

        RuleForEach(x => x.WorkoutExercises)
            .SetValidator(new WorkoutExerciseDtoValidator(exerciseRepository));
    }

    // Stays a validation failure rather than a 403: the message deliberately reports "not found" so the
    // caller cannot probe which workout plan ids exist.
    private async Task<bool> BelongToCallingAthlete(CreateWorkoutCommand command, CancellationToken ct)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(ct);

        var plan = await _workoutPlanRepository.GetAsync(command.WorkoutPlanId);

        return plan is not null && athleteId is not null && plan.AthleteId == athleteId;
    }
}
