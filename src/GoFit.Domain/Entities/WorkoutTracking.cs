using GoFit.Domain.Common;

namespace GoFit.Domain.Entities;

public class WorkoutTracking : BaseEntity
{
    /// <summary>Null once the planned workout is deleted; the tracking stays in the athlete's history.</summary>
    public Guid? WorkoutId { get; set; }
    public Workout? Workout { get; set; }
    /// <summary>The workout's name when the tracking started.</summary>
    public string WorkoutName { get; set; }
    public Guid AthleteId { get; set; }
    public Athlete Athlete { get; set; }
    public DateTime StartWorkoutDate { get; set; }
    public DateTime? EndWorkoutDate { get; set; }
    public DateTime? CancelledDate { get; set; }
    public string? Note { get; set; }
    public ICollection<WorkoutSetTracking> Sets { get; set; }
}
