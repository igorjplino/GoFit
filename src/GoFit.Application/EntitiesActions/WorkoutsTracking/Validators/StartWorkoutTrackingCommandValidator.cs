using FluentValidation;
using GoFit.Application.Common.Validators;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;

/// <summary>
/// Shape and business rules for starting a workout. Ownership of the workout is checked by
/// StartWorkoutTrackingAuthorizer, which answers 403 rather than a validation error.
/// </summary>
public class StartWorkoutTrackingCommandValidator : AbstractValidator<StartWorkoutTrackingCommand>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public StartWorkoutTrackingCommandValidator(
        IWorkoutRepository workoutRepository,
        IWorkoutTrackingRepository workoutTrackingRepository,
        ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;

        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.WorkoutId)
            .SetValidator(new EntityMustExistsValidator<Workout>(workoutRepository));

        RuleFor(x => x.Note)
            .MaximumLength(300).When(x => x.Note is not null);

        RuleFor(x => x)
            .CustomAsync(EnsureNoActiveWorkout);
    }

    // One active workout per athlete: a business rule, not an authorization decision, so it stays a 400.
    // Backed by a unique filtered index on AthleteId WHERE EndWorkoutDate IS NULL AND CancelledDate IS NULL.
    private async Task EnsureNoActiveWorkout(StartWorkoutTrackingCommand command, ValidationContext<StartWorkoutTrackingCommand> context, CancellationToken ct)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(ct);

        if (athleteId is null)
            return;

        var active = await _workoutTrackingRepository.GetActiveByAthleteIdAsync(athleteId.Value);

        if (active is not null)
            context.AddFailure(nameof(command.WorkoutId), "You already have an active workout in progress. Finish or cancel it before starting a new one.");
    }
}
