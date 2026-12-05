using FluentValidation;
using FluentValidation.Results;
using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Commands;

/// <summary>
/// Sets the order of a plan's workouts (its days): the first id becomes day 1, the second day 2, and so on.
/// </summary>
public record ReorderWorkoutsCommand(Guid WorkoutPlanId, List<Guid> WorkoutIds)
    : IRequest<Result<Guid?>>, IRequireActor
{ }

public class ReorderWorkoutsCommandHandler : IRequestHandler<ReorderWorkoutsCommand, Result<Guid?>>
{
    public const string MustListEveryWorkoutMessage = "The new order must list every workout of the plan exactly once.";

    private readonly IWorkoutPlanRepository _workoutPlanRepository;
    private readonly ICurrentActor _currentActor;

    public ReorderWorkoutsCommandHandler(IWorkoutPlanRepository workoutPlanRepository, ICurrentActor currentActor)
    {
        _workoutPlanRepository = workoutPlanRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid?>> Handle(ReorderWorkoutsCommand request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        var plan = await _workoutPlanRepository.GetAsync(request.WorkoutPlanId);

        // A plan owned by another athlete answers 404, not 403, so its existence stays hidden.
        if (plan is null || plan.AthleteId != athleteId)
            return default;

        // Checked here rather than in the validator so that a plan the caller doesn't own answers 404 first.
        var workoutIds = await _workoutPlanRepository.ListWorkoutIdsAsync(plan.Id);

        if (request.WorkoutIds.Count != workoutIds.Count || !workoutIds.ToHashSet().SetEquals(request.WorkoutIds))
            return new ValidationException(
                [new ValidationFailure(nameof(request.WorkoutIds), MustListEveryWorkoutMessage)]);

        await _workoutPlanRepository.ReorderWorkoutsAsync(plan.Id, request.WorkoutIds);

        return plan.Id;
    }
}
