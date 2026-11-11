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
    private readonly IWorkoutRepository _workoutRepository;
    private readonly ICurrentActor _currentActor;

    public StartWorkoutCommandHandler(
        IWorkoutTrackingRepository workoutTrackingRepository,
        IWorkoutRepository workoutRepository,
        ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _workoutRepository = workoutRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid>> Handle(StartWorkoutTrackingCommand request, CancellationToken cancellationToken)
    {
        // Non-null: the command is IRequireAthlete, so AuthorizationBehaviour has already answered 403 if
        // the account has no athlete.
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        // Non-null: StartWorkoutTrackingCommandValidator has already checked the workout exists.
        var workout = await _workoutRepository.GetAsync(request.WorkoutId);

        var workoutTracking = ToEntity(request, workout!, athleteId!.Value);

        return await _workoutTrackingRepository.CreateAsync(workoutTracking);
    }

    private static WorkoutTracking ToEntity(StartWorkoutTrackingCommand request, Workout workout, Guid athleteId)
        => new()
        {
            WorkoutId = workout.Id,
            WorkoutName = workout.Name,
            AthleteId = athleteId,
            StartWorkoutDate = DateTime.UtcNow,
            Note = request.Note,
            Sets = []
        };
}
