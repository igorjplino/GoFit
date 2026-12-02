using GoFit.Domain.Entities;
using WorkoutDto = GoFit.Application.EntitiesActions.Workouts.Dtos.WorkoutDto;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;

internal static class WorkoutTrackingDtoMapper
{
    public static WorkoutTrackingDto ToDto(WorkoutTracking workoutTracking)
        => new()
        {
            Id = workoutTracking.Id,
            WorkoutId = workoutTracking.WorkoutId,
            WorkoutName = workoutTracking.WorkoutName,
            Workout = workoutTracking.Workout is null
                ? null
                : new WorkoutDto
                {
                    Id = workoutTracking.Workout.Id,
                    WorkoutPlanId = workoutTracking.Workout.WorkoutPlanId,
                    Name = workoutTracking.Workout.Name,
                    Description = workoutTracking.Workout.Description,
                    Order = workoutTracking.Workout.Order
                },
            StartWorkoutDate = workoutTracking.StartWorkoutDate,
            EndWorkoutDate = workoutTracking.EndWorkoutDate,
            CancelledDate = workoutTracking.CancelledDate,
            Note = workoutTracking.Note,
            // Ordered explicitly: the n-th logged set pairs with the n-th planned set by position, and nothing
            // else guarantees the order rows come back from the database in. The set commands keep it contiguous.
            Sets = workoutTracking.Sets.OrderBy(o => o.Order).Select(o => new WorkoutSetTrackingDto
            {
                ExerciseId = o.ExerciseId,
                ExerciseName = o.ExerciseName,
                Order = o.Order,
                Repetitions = o.Repetitions,
                Weight = o.Weight
            }).ToList()
        };

    public static WorkoutTrackingSummaryDto ToSummaryDto(WorkoutTracking workoutTracking)
        => new()
        {
            Id = workoutTracking.Id,
            WorkoutId = workoutTracking.WorkoutId,
            WorkoutName = workoutTracking.WorkoutName,
            StartWorkoutDate = workoutTracking.StartWorkoutDate,
            EndWorkoutDate = workoutTracking.EndWorkoutDate,
            CancelledDate = workoutTracking.CancelledDate,
            Note = workoutTracking.Note,
            SetCount = workoutTracking.Sets.Count
        };
}
