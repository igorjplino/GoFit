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

    /// <summary>
    /// For each of <paramref name="exerciseIds"/>, the sets of that exercise from the athlete's most recent finished
    /// (not cancelled) workout that started before <paramref name="before"/> and included it, whichever workout that was.
    /// Each set comes with its <see cref="WorkoutSetTracking.WorkoutTracking"/> loaded; exercises never performed are absent.
    /// </summary>
    Task<List<WorkoutSetTracking>> ListLatestSetsByExerciseAsync(
        Guid athleteId, IReadOnlyCollection<Guid> exerciseIds, DateTime before);
}
