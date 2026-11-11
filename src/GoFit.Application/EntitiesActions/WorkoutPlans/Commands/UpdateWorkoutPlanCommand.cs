using MediatR;
using GoFit.Application.Interfaces;
using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Commands;

public record UpdateWorkoutPlanCommand(Guid WorkoutPlanId, string Title, string? Description)
    : IRequest<Result<Guid?>>, IRequireActor
{ }

public class UpdateWorkoutPlanCommandHandler : IRequestHandler<UpdateWorkoutPlanCommand, Result<Guid?>>
{
    private readonly IWorkoutPlanRepository _workoutPlanRepository;
    private readonly ICurrentActor _currentActor;

    public UpdateWorkoutPlanCommandHandler(IWorkoutPlanRepository workoutPlanRepository, ICurrentActor currentActor)
    {
        _workoutPlanRepository = workoutPlanRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid?>> Handle(UpdateWorkoutPlanCommand request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        var plan = await _workoutPlanRepository.GetAsync(request.WorkoutPlanId);

        // A plan owned by another athlete answers 404, not 403: existence stays hidden here, unlike
        // workout tracking, where the caller already knows the id they are acting on.
        if (plan is null || plan.AthleteId != athleteId)
            return default;

        await _workoutPlanRepository.UpdateTitleAndDescriptionAsync(plan.Id, request.Title, request.Description);

        return plan.Id;
    }
}
