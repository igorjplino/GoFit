using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Domain.Entities;

namespace GoFit.Application.Interfaces;

public interface IWorkoutTrackingRepository : IBaseRepository<WorkoutTracking>
{
    Task<WorkoutTracking?> GetWithSetsAsync(Guid id);
    Task<WorkoutTracking?> GetActiveByAthleteIdAsync(Guid athleteId);
    Task CancelWorkoutTrackingAsync(Guid id, DateTime cancelledDate);
    Task FinishWorkoutTrackingAsync(Guid id, DateTime endWorkoutDate);

    /// <summary>
    /// One page of the athlete's workout trackings that are no longer active - finished or cancelled -
    /// most recently started first, narrowed by <paramref name="status"/>. The active tracking, if any, is excluded.
    /// </summary>
    Task<(List<WorkoutTracking> Items, int Total)> ListHistoryPageByAthleteIdAsync(
        Guid athleteId, WorkoutHistoryStatus status, int skip, int take);

    /// <summary>How many of the athlete's past workouts were completed and how many were cancelled.</summary>
    Task<(int Completed, int Cancelled)> CountHistoryByAthleteIdAsync(Guid athleteId);
}
