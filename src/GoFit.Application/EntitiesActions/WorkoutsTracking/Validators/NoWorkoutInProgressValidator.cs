using FluentValidation;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;

/// <summary>
/// Rejects the command while the caller has a workout in progress. Included by the commands that create or
/// edit workout plans and workouts: the active-workout screen pairs logged sets with planned sets by position,
/// so the plan must not change under a running workout.
/// </summary>
public class NoWorkoutInProgressValidator<T> : AbstractValidator<T>
{
    public const string Message = "You have a workout in progress. Finish or cancel it before changing your workout plans.";

    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public NoWorkoutInProgressValidator(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;

        RuleFor(x => x)
            .MustAsync(HasNoWorkoutInProgress)
            .OverridePropertyName("WorkoutTracking")
            .WithMessage(Message);
    }

    private async Task<bool> HasNoWorkoutInProgress(T _, CancellationToken ct)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(ct);
        if (athleteId is null)
            return true;

        return await _workoutTrackingRepository.GetActiveByAthleteIdAsync(athleteId.Value) is null;
    }
}
