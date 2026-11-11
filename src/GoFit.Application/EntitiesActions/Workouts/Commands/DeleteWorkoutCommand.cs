using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using MediatR;

namespace GoFit.Application.EntitiesActions.Workouts.Commands;

public record DeleteWorkoutCommand(Guid WorkoutId) : IRequest<Result<Guid?>>, IRequireActor
{ }

public class DeleteWorkoutCommandHandler : IRequestHandler<DeleteWorkoutCommand, Result<Guid?>>
{
    private readonly IWorkoutRepository _workoutRepository;
    private readonly ICurrentActor _currentActor;

    public DeleteWorkoutCommandHandler(IWorkoutRepository workoutRepository, ICurrentActor currentActor)
    {
        _workoutRepository = workoutRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid?>> Handle(DeleteWorkoutCommand request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        var workout = await _workoutRepository.GetWithDetailsAsync(request.WorkoutId);

        if (workout is null)
            return default;

        if (workout.WorkoutPlan.AthleteId != athleteId)
            return default;

        await _workoutRepository.DeleteAsync(workout.Id);

        return workout.Id;
    }
}
