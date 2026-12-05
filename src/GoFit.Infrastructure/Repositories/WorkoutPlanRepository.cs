using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using GoFit.Infrastructure.Contexts;
using GoFit.Infrastructure.Contexts.GoFitDb;
using Microsoft.EntityFrameworkCore;

namespace GoFit.Infrastructure.Repositories;

public class WorkoutPlanRepository : BaseRepository<WorkoutPlan>, IWorkoutPlanRepository
{
    public WorkoutPlanRepository(GoFitDbContext context)
        : base(context)
    { }

    public async Task<WorkoutPlan?> GetPlanWithDetailsAsync(Guid id)
    {
        return await GetAsync(
            expression: x => x.Id == id,
            includes: source => 
                source
                    .Include(plan => plan.Workouts)
                        .ThenInclude(workout => workout.WorkoutExercises)
                            .ThenInclude(workoutSets => workoutSets.Sets)
                    .Include(plan => plan.Workouts)
                        .ThenInclude(workout => workout.WorkoutExercises)
                            .ThenInclude(workoutExercise => workoutExercise.Exercise));
    }

    public async Task<List<WorkoutPlan>> ListPlansByAthleteIdAsync(Guid athleteId)
    {
        return await ListAsync(
            expression: x => x.AthleteId == athleteId,
            includes: source =>
                source
                    .Include(plan => plan.Workouts)
                        .ThenInclude(workout => workout.WorkoutExercises)
                            .ThenInclude(workoutExercise => workoutExercise.Sets)
                    .Include(plan => plan.Workouts)
                        .ThenInclude(workout => workout.WorkoutExercises)
                            .ThenInclude(workoutExercise => workoutExercise.Exercise));
    }

    public async Task UpdateTitleAndDescriptionAsync(Guid id, string title, string? description)
    {
        await Context.WorkoutsPlan
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(p => p
                .SetProperty(x => x.Title, title)
                .SetProperty(x => x.Description, description));
    }

    public async Task<List<Guid>> ListWorkoutIdsAsync(Guid workoutPlanId)
    {
        return await Context.Workouts
            .Where(x => x.WorkoutPlanId == workoutPlanId)
            .Select(x => x.Id)
            .ToListAsync();
    }

    public async Task ReorderWorkoutsAsync(Guid workoutPlanId, IReadOnlyList<Guid> orderedWorkoutIds)
    {
        // Disposing the transaction without committing rolls it back, so a failure keeps the old order.
        await using var transaction = await Context.Database.BeginTransactionAsync();

        for (var position = 0; position < orderedWorkoutIds.Count; position++)
        {
            var workoutId = orderedWorkoutIds[position];
            var order = position;

            await Context.Workouts
                .Where(x => x.Id == workoutId && x.WorkoutPlanId == workoutPlanId)
                .ExecuteUpdateAsync(w => w.SetProperty(x => x.Order, order));
        }

        await transaction.CommitAsync();
    }
}
