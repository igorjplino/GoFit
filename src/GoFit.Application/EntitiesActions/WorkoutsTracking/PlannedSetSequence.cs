using GoFit.Domain.Entities;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking;

/// <summary>
/// A workout's planned sets in the order they are performed: exercises by <c>Order</c>, then each exercise's sets
/// by <c>Order</c>. The n-th logged set pairs with the n-th entry. The athlete client flattens the plan the same way.
/// </summary>
public static class PlannedSetSequence
{
    public static IReadOnlyList<(WorkoutExercise Exercise, WorkoutSet Set)> Flatten(Workout? workout)
    {
        if (workout is null)
            return [];

        return workout.WorkoutExercises
            .OrderBy(exercise => exercise.Order)
            .SelectMany(exercise => exercise.Sets
                .OrderBy(set => set.Order)
                .Select(set => (exercise, set)))
            .ToList();
    }
}
