using FluentValidation;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.Workouts.Validators;

public class DeleteWorkoutCommandValidator : AbstractValidator<DeleteWorkoutCommand>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public DeleteWorkoutCommandValidator(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;

        RuleFor(x => x.WorkoutId)
            .MustAsync(IsNotInProgress)
            .WithMessage("This workout is in progress. Finish or cancel it before deleting it.");
    }

    // The active-workout screen needs the planned workout, so it can't go while a tracking follows it.
    // Finished and cancelled trackings survive the delete. Only the caller's own active tracking is checked,
    // so a workout that isn't theirs still answers the handler's 404.
    private async Task<bool> IsNotInProgress(Guid workoutId, CancellationToken ct)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(ct);
        if (athleteId is null)
            return true;

        var active = await _workoutTrackingRepository.GetActiveByAthleteIdAsync(athleteId.Value);

        return active?.WorkoutId != workoutId;
    }
}
