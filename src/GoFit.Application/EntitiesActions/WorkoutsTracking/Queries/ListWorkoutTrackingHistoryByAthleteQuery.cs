using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces.Services;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;

public record ListWorkoutTrackingHistoryByAthleteQuery
    : IRequest<Result<List<WorkoutTrackingSummaryDto>>>, IRequireActor
{ }

public class ListWorkoutTrackingHistoryByAthleteQueryHandler
    : IRequestHandler<ListWorkoutTrackingHistoryByAthleteQuery, Result<List<WorkoutTrackingSummaryDto>>>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public ListWorkoutTrackingHistoryByAthleteQueryHandler(
        IWorkoutTrackingRepository workoutTrackingRepository,
        ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<List<WorkoutTrackingSummaryDto>>> Handle(ListWorkoutTrackingHistoryByAthleteQuery request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return Enumerable.Empty<WorkoutTrackingSummaryDto>().ToList();

        List<WorkoutTracking> history = await _workoutTrackingRepository.ListHistoryByAthleteIdAsync(athleteId.Value);

        if (history is null)
            return Enumerable.Empty<WorkoutTrackingSummaryDto>().ToList();

        return history.Select(WorkoutTrackingDtoMapper.ToSummaryDto).ToList();
    }
}
