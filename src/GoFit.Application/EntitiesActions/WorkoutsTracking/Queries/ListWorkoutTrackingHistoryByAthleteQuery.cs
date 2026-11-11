using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces.Services;
using GoFit.Application.Interfaces;
using GoFit.Application.Models;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;

public record ListWorkoutTrackingHistoryByAthleteQuery
    : BaseFilters,
        IRequest<Result<WorkoutHistoryPageDto>>, IRequireActor
{
    public WorkoutHistoryStatus Status { get; init; } = WorkoutHistoryStatus.All;
}

public class ListWorkoutTrackingHistoryByAthleteQueryHandler
    : IRequestHandler<ListWorkoutTrackingHistoryByAthleteQuery, Result<WorkoutHistoryPageDto>>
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

    public async Task<Result<WorkoutHistoryPageDto>> Handle(ListWorkoutTrackingHistoryByAthleteQuery request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return new WorkoutHistoryPageDto(request.PageNumber, request.PageSize, 0, [], 0, 0);

        var (items, total) = await _workoutTrackingRepository.ListHistoryPageByAthleteIdAsync(
            athleteId.Value, request.Status, request.Skip, request.PageSize);

        var (completed, cancelled) = await _workoutTrackingRepository.CountHistoryByAthleteIdAsync(athleteId.Value);

        return new WorkoutHistoryPageDto(
            request.PageNumber,
            request.PageSize,
            total,
            items.Select(WorkoutTrackingDtoMapper.ToSummaryDto).ToList().AsReadOnly(),
            completed,
            cancelled);
    }
}
