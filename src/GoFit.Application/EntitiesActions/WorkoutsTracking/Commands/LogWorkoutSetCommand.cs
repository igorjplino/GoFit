using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;

public record LogWorkoutSetCommand(
    Guid WorkoutsTrackingId,
    int Repetitions,
    float Weight)
    : IRequest<Result<WorkoutTrackingDto>>, IWorkoutTrackingCommand
{ }

public class LogWorkoutSetCommandHandler : IRequestHandler<LogWorkoutSetCommand, Result<WorkoutTrackingDto>>
{
    private readonly IWorkoutSetTrackingRepository _workoutSetTrackingRepository;
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly IWorkoutRepository _workoutRepository;

    public LogWorkoutSetCommandHandler(
        IWorkoutSetTrackingRepository workoutSetTrackingRepository,
        IWorkoutTrackingRepository workoutTrackingRepository,
        IWorkoutRepository workoutRepository)
    {
        _workoutSetTrackingRepository = workoutSetTrackingRepository;
        _workoutTrackingRepository = workoutTrackingRepository;
        _workoutRepository = workoutRepository;
    }

    public async Task<Result<WorkoutTrackingDto>> Handle(LogWorkoutSetCommand request, CancellationToken cancellationToken)
    {
        // Validation already guaranteed the tracking exists, belongs to the caller, is in progress
        // and still has a planned set left to log.
        var tracking = await _workoutTrackingRepository.GetWithSetsAsync(request.WorkoutsTrackingId);
        var workout = await _workoutRepository.GetWithDetailsAsync(tracking!.WorkoutId!.Value);

        // Sets are completed in sequence, so a new set always takes the next position: the n-th logged set
        // pairs with the n-th planned set. The exercise is recorded now so the set keeps it if the plan changes.
        var position = tracking.Sets.Count;
        var planned = PlannedSetSequence.Flatten(workout)[position];

        await _workoutSetTrackingRepository.CreateAsync(new WorkoutSetTracking
        {
            WorkoutTrackingId = request.WorkoutsTrackingId,
            ExerciseId = planned.Exercise.ExerciseId,
            ExerciseName = planned.Exercise.Exercise.Name!,
            Order = position,
            Repetitions = request.Repetitions,
            Weight = request.Weight
        });

        var workoutTracking = await _workoutTrackingRepository.GetWithSetsAsync(request.WorkoutsTrackingId);

        return WorkoutTrackingDtoMapper.ToDto(workoutTracking!);
    }
}
