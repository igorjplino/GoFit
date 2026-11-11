namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;

/// <summary>Which past workouts a history page shows.</summary>
public enum WorkoutHistoryStatus
{
    /// <summary>Finished and cancelled.</summary>
    All,

    /// <summary>Finished, not cancelled.</summary>
    Completed,

    /// <summary>Cancelled.</summary>
    Cancelled
}
