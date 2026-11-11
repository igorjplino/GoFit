using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Commands;

public record DeleteWorkoutPlanCommand(Guid WorkoutPlanId) : IRequest<Result<Guid?>>, IRequireActor
{ }

public class DeleteWorkoutPlanCommandHandler : IRequestHandler<DeleteWorkoutPlanCommand, Result<Guid?>>
{
    private readonly IWorkoutPlanRepository _workoutPlanRepository;
    private readonly ICurrentActor _currentActor;

    public DeleteWorkoutPlanCommandHandler(IWorkoutPlanRepository workoutPlanRepository, ICurrentActor currentActor)
    {
        _workoutPlanRepository = workoutPlanRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid?>> Handle(DeleteWorkoutPlanCommand request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        var plan = await _workoutPlanRepository.GetAsync(request.WorkoutPlanId);

        // A plan owned by another athlete answers 404, not 403, so its existence stays hidden.
        if (plan is null || plan.AthleteId != athleteId)
            return default;

        // The database cascades the plan's workouts away and sets their trackings' WorkoutId to null,
        // so the athlete's history survives with the stored workout name.
        await _workoutPlanRepository.DeleteAsync(plan.Id);

        return plan.Id;
    }
}
