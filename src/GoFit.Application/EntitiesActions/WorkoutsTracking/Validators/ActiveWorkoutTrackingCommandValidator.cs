using FluentValidation;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;

/// <summary>
/// Rules shared by every command that changes an existing workout tracking: the tracking exists and is still
/// in progress (neither finished nor cancelled).
/// </summary>
/// <remarks>
/// Identity and ownership are not checked here. "The caller has a linked athlete" is IRequireAthlete on
/// <see cref="IWorkoutTrackingCommand"/>, and "the caller owns this tracking" is
/// WorkoutTrackingOwnershipAuthorizer; both answer 403 through AuthorizationBehaviour, which runs before
/// validation. By the time any rule below runs, ownership is already established.
/// </remarks>
public abstract class ActiveWorkoutTrackingCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : IWorkoutTrackingCommand
{
    private const string TrackingContextKey = "WorkoutTracking";
    private const string TrackingWithSetsContextKey = "WorkoutTrackingWithSets";

    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;

    protected ActiveWorkoutTrackingCommandValidator(IWorkoutTrackingRepository workoutTrackingRepository)
    {
        _workoutTrackingRepository = workoutTrackingRepository;

        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.WorkoutsTrackingId)
            .MustAsync(TrackingExists).WithMessage("Workout tracking not found.");

        RuleFor(x => x)
            .CustomAsync(EnsureNotAlreadyFinished);

        RuleFor(x => x)
            .CustomAsync(EnsureNotAlreadyCancelled);
    }

    protected virtual string AlreadyFinishedMessage => "This workout has already been finished and cannot be modified.";

    protected virtual string AlreadyCancelledMessage => "This workout has already been cancelled and cannot be modified.";

    /// <summary>
    /// The tracking with its logged sets, or null when any of the shared rules fails. That failure is already
    /// reported, so a derived rule should skip its own check instead of adding a second, misleading error.
    /// </summary>
    protected async Task<WorkoutTracking?> GetModifiableTrackingWithSetsAsync(TCommand command, ValidationContext<TCommand> context, CancellationToken ct)
    {
        var tracking = await GetTracking(command.WorkoutsTrackingId, context, ct);

        if (tracking is null || tracking.EndWorkoutDate is not null || tracking.CancelledDate is not null)
        {
            return null;
        }

        if (context.RootContextData.TryGetValue(TrackingWithSetsContextKey, out var cached))
        {
            return (WorkoutTracking?)cached;
        }

        var trackingWithSets = await _workoutTrackingRepository.GetWithSetsAsync(command.WorkoutsTrackingId);
        context.RootContextData[TrackingWithSetsContextKey] = trackingWithSets!;
        return trackingWithSets;
    }

    private async Task<bool> TrackingExists(TCommand command, Guid trackingId, ValidationContext<TCommand> context, CancellationToken ct)
        => await GetTracking(trackingId, context, ct) is not null;

    private async Task EnsureNotAlreadyFinished(TCommand command, ValidationContext<TCommand> context, CancellationToken ct)
    {
        var tracking = await GetTracking(command.WorkoutsTrackingId, context, ct);

        if (tracking?.EndWorkoutDate is not null)
            context.AddFailure(nameof(command.WorkoutsTrackingId), AlreadyFinishedMessage);
    }

    private async Task EnsureNotAlreadyCancelled(TCommand command, ValidationContext<TCommand> context, CancellationToken ct)
    {
        var tracking = await GetTracking(command.WorkoutsTrackingId, context, ct);

        if (tracking?.CancelledDate is not null)
            context.AddFailure(nameof(command.WorkoutsTrackingId), AlreadyCancelledMessage);
    }

    // Cached on the validation context so every rule above shares one fetch per entity, instead of
    // each rule independently re-querying for the same tracking row.
    private async Task<WorkoutTracking?> GetTracking(Guid id, ValidationContext<TCommand> context, CancellationToken ct)
    {
        if (context.RootContextData.TryGetValue(TrackingContextKey, out var cached))
            return (WorkoutTracking?)cached;

        var tracking = await _workoutTrackingRepository.GetAsync(id);
        context.RootContextData[TrackingContextKey] = tracking!;
        return tracking;
    }
}
