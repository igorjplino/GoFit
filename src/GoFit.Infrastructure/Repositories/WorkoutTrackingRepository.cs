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
