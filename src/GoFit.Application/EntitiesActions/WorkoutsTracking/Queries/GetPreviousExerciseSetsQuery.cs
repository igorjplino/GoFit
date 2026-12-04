using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;

/// <summary>
/// The caller's "last time" for each of <paramref name="ExerciseIds"/>: per exercise, its sets from the most recent
/// finished (not cancelled) workout that started before <paramref name="Before"/> and included it, in any workout.
/// Exercises never performed before are left out. Only the caller's own history is read.
/// </summary>
public record GetPreviousExerciseSetsQuery(IReadOnlyList<Guid> ExerciseIds, DateTime Before)
    : IRequest<Result<List<PreviousExerciseSetsDto>>>, IRequireActor
{ }

public class GetPreviousExerciseSetsQueryHandler
    : IRequestHandler<GetPreviousExerciseSetsQuery, Result<List<PreviousExerciseSetsDto>>>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public GetPreviousExerciseSetsQueryHandler(
        IWorkoutTrackingRepository workoutTrackingRepository,
        ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<List<PreviousExerciseSetsDto>>> Handle(
        GetPreviousExerciseSetsQuery request,
        CancellationToken cancellationToken)
    {
        var exerciseIds = request.ExerciseIds.Distinct().ToList();

        if (exerciseIds.Count == 0)
            return new List<PreviousExerciseSetsDto>();

        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return new List<PreviousExerciseSetsDto>();

        var sets = await _workoutTrackingRepository.ListLatestSetsByExerciseAsync(
            athleteId.Value, exerciseIds, request.Before);

        List<PreviousExerciseSetsDto> previous = sets
            .Where(set => set.ExerciseId is not null)
            .GroupBy(set => set.ExerciseId!.Value)
            .Select(group =>
            {
                var first = group.First();
                return new PreviousExerciseSetsDto
                {
                    ExerciseId = group.Key,
                    WorkoutTrackingId = first.WorkoutTrackingId,
                    PerformedDate = first.WorkoutTracking.StartWorkoutDate,
                    Sets = group
                        .OrderBy(set => set.Order)
                        .Select(set => new PreviousSetDto(set.Repetitions, set.Weight))
                        .ToList()
                };
            })
            .ToList();

        return previous;
    }
}
