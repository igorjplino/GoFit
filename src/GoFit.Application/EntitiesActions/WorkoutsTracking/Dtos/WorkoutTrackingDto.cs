using GoFit.Application.EntitiesActions.Workouts.Dtos;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;

public record WorkoutTrackingDto
{
    public Guid Id { get; set; }
    public Guid? WorkoutId { get; set; }
    public string WorkoutName { get; set; }
    /// <summary>Null when the planned workout has been deleted.</summary>
    public WorkoutDto? Workout { get; set; }
    public DateTime StartWorkoutDate { get; set; }
    public DateTime? EndWorkoutDate { get; set; }
    public DateTime? CancelledDate { get; set; }
    public string? Note { get; set; }
    public ICollection<WorkoutSetTrackingDto> Sets { get; set; }
}
