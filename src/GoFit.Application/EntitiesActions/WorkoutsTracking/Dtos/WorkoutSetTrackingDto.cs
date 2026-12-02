namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;

public record WorkoutSetTrackingDto
{
    /// <summary>Null once the exercise has been deleted; <see cref="ExerciseName"/> keeps its name.</summary>
    public Guid? ExerciseId { get; set; }
    public string ExerciseName { get; set; }
    public int Repetitions { get; set; }
    public float Weight { get; set; }
    public int Order { get; set; }
}
