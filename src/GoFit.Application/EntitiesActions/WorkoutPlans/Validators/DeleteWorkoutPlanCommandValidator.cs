using FluentValidation;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Validators;

public class DeleteWorkoutPlanCommandValidator : AbstractValidator<DeleteWorkoutPlanCommand>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public DeleteWorkoutPlanCommandValidator(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;

        RuleFor(x => x.WorkoutPlanId)
            .MustAsync(HasNoWorkoutInProgress)
            .WithMessage("A workout from this plan is in progress. Finish or cancel it before deleting the plan.");
    }

    // Same rule as deleting a single workout: the active-workout screen needs its planned workout.
    // Only the caller's own active tracking is checked, so a plan that isn't theirs still answers the handler's 404.
    private async Task<bool> HasNoWorkoutInProgress(Guid workoutPlanId, CancellationToken ct)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(ct);
        if (athleteId is null)
            return true;

        var active = await _workoutTrackingRepository.GetActiveByAthleteIdAsync(athleteId.Value);

        return active?.Workout?.WorkoutPlanId != workoutPlanId;
    }
}
