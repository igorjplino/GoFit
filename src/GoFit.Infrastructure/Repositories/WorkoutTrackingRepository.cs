using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using GoFit.Infrastructure.Contexts;
using GoFit.Infrastructure.Contexts.GoFitDb;
using Microsoft.EntityFrameworkCore;

namespace GoFit.Infrastructure.Repositories;

public class WorkoutTrackingRepository : BaseRepository<WorkoutTracking>, IWorkoutTrackingRepository
{
    public WorkoutTrackingRepository(GoFitDbContext context)
        : base(context)
    { }

    public async Task<WorkoutTracking?> GetWithSetsAsync(Guid id)
    {
        return await GetAsync(
            expression: x => x.Id == id,
            includes: source =>
                source
                    .Include(o => o.Sets)
                    .Include(o => o.Workout));
    }

    public async Task<WorkoutTracking?> GetActiveByAthleteIdAsync(Guid athleteId)
    {
        return await GetAsync(
            expression: x => x.AthleteId == athleteId && x.EndWorkoutDate == null && x.CancelledDate == null,
            includes: source =>
                source
                    .Include(o => o.Sets)
                    .Include(o => o.Workout));
    }

    public async Task<(List<WorkoutTracking> Items, int Total)> ListHistoryPageByAthleteIdAsync(
        Guid athleteId, WorkoutHistoryStatus status, int skip, int take)
    {
        IQueryable<WorkoutTracking> query = HistoryOf(athleteId);

        query = status switch
        {
            WorkoutHistoryStatus.Completed => query.Where(x => x.CancelledDate == null),
            WorkoutHistoryStatus.Cancelled => query.Where(x => x.CancelledDate != null),
            _ => query
        };

        var total = await query.CountAsync();

        var items = await query
            .Include(o => o.Sets)
            .Include(o => o.Workout)
            .OrderByDescending(x => x.StartWorkoutDate)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return (items, total);
    }

    public async Task<(int Completed, int Cancelled)> CountHistoryByAthleteIdAsync(Guid athleteId)
    {
        // Grouping by a constant gives one aggregate row, or none when there is no history.
        var counts = await HistoryOf(athleteId)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Completed = g.Count(x => x.CancelledDate == null),
                Cancelled = g.Count(x => x.CancelledDate != null)
            })
            .SingleOrDefaultAsync();

        return (counts?.Completed ?? 0, counts?.Cancelled ?? 0);
    }

    public async Task<List<WorkoutSetTracking>> ListLatestSetsByExerciseAsync(
        Guid athleteId, IReadOnlyCollection<Guid> exerciseIds, DateTime before)
    {
        if (exerciseIds.Count == 0)
            return [];

        var ids = exerciseIds.ToArray();

        // The athlete's sets of these exercises from finished (not cancelled) workouts started before the cut-off.
        IQueryable<WorkoutSetTracking> candidates = Context.WorkoutSetsTracking
            .Where(s => s.ExerciseId != null && ids.Contains(s.ExerciseId.Value)
                && s.WorkoutTracking.AthleteId == athleteId
                && s.WorkoutTracking.EndWorkoutDate != null
                && s.WorkoutTracking.CancelledDate == null
                && s.WorkoutTracking.StartWorkoutDate < before);

        // Per exercise, the most recent of those workouts that included it.
        var latest = await candidates
            .GroupBy(s => s.ExerciseId!.Value)
            .Select(g => new
            {
                ExerciseId = g.Key,
                WorkoutTrackingId = g
                    .OrderByDescending(s => s.WorkoutTracking.StartWorkoutDate)
                    .ThenByDescending(s => s.WorkoutTrackingId)
                    .Select(s => s.WorkoutTrackingId)
                    .First()
            })
            .ToListAsync();

        if (latest.Count == 0)
            return [];

        var trackingIds = latest.Select(x => x.WorkoutTrackingId).Distinct().ToArray();

        var sets = await candidates
            .Where(s => trackingIds.Contains(s.WorkoutTrackingId))
            .Include(s => s.WorkoutTracking)
            .ToListAsync();

        // A workout can be the latest for one exercise but not another; keep only the matching pairs.
        var wanted = latest.Select(x => (x.ExerciseId, x.WorkoutTrackingId)).ToHashSet();

        return sets
            .Where(s => wanted.Contains((s.ExerciseId!.Value, s.WorkoutTrackingId)))
            .ToList();
    }

    // Finished or cancelled: everything except the active tracking.
    private IQueryable<WorkoutTracking> HistoryOf(Guid athleteId)
        => Context.WorkoutsTracking
            .Where(x => x.AthleteId == athleteId && (x.EndWorkoutDate != null || x.CancelledDate != null));

    public async Task CancelWorkoutTrackingAsync(Guid id, DateTime cancelledDate)
    {
        await Context.WorkoutsTracking
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(wt => wt.SetProperty(x => x.CancelledDate, cancelledDate));
    }

    public async Task FinishWorkoutTrackingAsync(Guid id, DateTime endWorkoutDate)
    {
        await Context.WorkoutsTracking
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(wt => wt.SetProperty(x => x.EndWorkoutDate, endWorkoutDate));
    }
}
