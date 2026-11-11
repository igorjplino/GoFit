using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;

public record StartWorkoutTrackingCommand(Guid WorkoutId, string? Note)
    : IRequest<Result<Guid>>, IRequireAthlete
{ }

public class StartWorkoutCommandHandler : IRequestHandler<StartWorkoutTrackingCommand, Result<Guid>>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public StartWorkoutCommandHandler(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid>> Handle(StartWorkoutTrackingCommand request, CancellationToken cancellationToken)
    {
        // Non-null: the command is IRequireAthlete, so AuthorizationBehaviour has already answered 403 if
        // the account has no athlete.
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        var workoutTracking = ToEntity(request, athleteId!.Value);

        return await _workoutTrackingRepository.CreateAsync(workoutTracking);
    }

    private static WorkoutTracking ToEntity(StartWorkoutTrackingCommand request, Guid athleteId)
        => new()
        {
            WorkoutId = request.WorkoutId,
            AthleteId = athleteId,
            StartWorkoutDate = DateTime.UtcNow,
            Note = request.Note,
            Sets = []
        };
}
