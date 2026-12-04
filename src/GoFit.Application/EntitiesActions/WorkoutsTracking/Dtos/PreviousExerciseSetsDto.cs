namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;

/// <summary>
/// What the athlete did for one exercise the last time they performed it: the sets of that exercise from their most
/// recent finished workout that included it, whichever workout that was.
/// </summary>
public record PreviousExerciseSetsDto
{
    public Guid ExerciseId { get; init; }
    public Guid WorkoutTrackingId { get; init; }
    /// <summary>When that workout started.</summary>
    public DateTime PerformedDate { get; init; }
    /// <summary>The exercise's sets in the order they were logged.</summary>
    public IReadOnlyList<PreviousSetDto> Sets { get; init; } = [];
}

public record PreviousSetDto(int Repetitions, float Weight);
