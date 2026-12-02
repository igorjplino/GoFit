using GoFit.Domain.Common;

namespace GoFit.Domain.Entities;
public class WorkoutSetTracking : BaseEntity
{
    public Guid WorkoutTrackingId { get; set; }
    public WorkoutTracking WorkoutTracking { get; set; }
    /// <summary>Null once the exercise is deleted; the set stays in the athlete's history.</summary>
    public Guid? ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    /// <summary>The exercise's name when the set was logged.</summary>
    public string ExerciseName { get; set; }
    public int Repetitions { get; set; }
    public float Weight { get; set; }
    public int Order { get; set; }
}
