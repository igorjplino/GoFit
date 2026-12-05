using GoFit.Domain.Entities;

namespace GoFit.Application.Interfaces;

public interface IWorkoutPlanRepository : IBaseRepository<WorkoutPlan>
{
    Task<WorkoutPlan?> GetPlanWithDetailsAsync(Guid id);
    Task<List<WorkoutPlan>> ListPlansByAthleteIdAsync(Guid athleteId);
    Task UpdateTitleAndDescriptionAsync(Guid id, string title, string? description);
    Task<List<Guid>> ListWorkoutIdsAsync(Guid workoutPlanId);
    /// <summary>Gives each workout its position in <paramref name="orderedWorkoutIds"/> as its order, in one transaction.</summary>
    Task ReorderWorkoutsAsync(Guid workoutPlanId, IReadOnlyList<Guid> orderedWorkoutIds);
}
