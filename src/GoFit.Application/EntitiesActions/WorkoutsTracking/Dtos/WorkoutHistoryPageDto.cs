using GoFit.Application.Models;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;

/// <summary>
/// One page of the athlete's history. The counts cover the whole history, not just this page,
/// so the status filter can show them without loading everything.
/// </summary>
public class WorkoutHistoryPageDto : PaginatedResult<WorkoutTrackingSummaryDto>
{
    public WorkoutHistoryPageDto(
        int pageNumber,
        int pageSize,
        int total,
        IReadOnlyList<WorkoutTrackingSummaryDto> items,
        int completedCount,
        int cancelledCount)
        : base(pageNumber, pageSize, total, items)
    {
        CompletedCount = completedCount;
        CancelledCount = cancelledCount;
    }

    public int CompletedCount { get; }
    public int CancelledCount { get; }
}
