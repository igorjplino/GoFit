using GoFit.Application.EntitiesActions.WorkoutsTracking;
using GoFit.Domain.Entities;

namespace GoFit.Api.UnitTests.WorkoutsTracking;
public class PlannedSetSequenceTests
{
    private static readonly Guid BenchPressId = Guid.NewGuid();
    private static readonly Guid SquatId = Guid.NewGuid();
    private static readonly Guid DeadliftId = Guid.NewGuid();

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public void WhenWorkoutIsFlattened_ShouldOrderExercisesThenSetsByOrder()
    {
        var bench0 = Set(order: 0);
        var bench1 = Set(order: 1);
        var squat0 = Set(order: 0);
        var squat1 = Set(order: 1);
        var squat2 = Set(order: 2);

        // Stored out of order at both levels: the sequence must follow Order, not storage order.
        var workout = Workout(
            Exercise(SquatId, order: 1, squat2, squat0, squat1),
            Exercise(BenchPressId, order: 0, bench1, bench0));

        var sequence = PlannedSetSequence.Flatten(workout);

        Assert.Equal(
            new[]
            {
                (BenchPressId, bench0.Id),
                (BenchPressId, bench1.Id),
                (SquatId, squat0.Id),
                (SquatId, squat1.Id),
                (SquatId, squat2.Id)
            },
            sequence.Select(entry => (entry.Exercise.ExerciseId, entry.Set.Id)));
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public void WhenWorkoutIsNull_ShouldReturnEmpty()
    {
        Assert.Empty(PlannedSetSequence.Flatten(null));
    }

    [Fact]
    [Trait("WorkoutTracking", "Sets")]
    public void WhenExerciseHasNoSets_ShouldContributeNothing()
    {
        var bench0 = Set(order: 0);
        var deadlift0 = Set(order: 0);

        var workout = Workout(
            Exercise(DeadliftId, order: 2, deadlift0),
            Exercise(SquatId, order: 1),
            Exercise(BenchPressId, order: 0, bench0));

        var sequence = PlannedSetSequence.Flatten(workout);

        Assert.Equal(
            new[] { (BenchPressId, bench0.Id), (DeadliftId, deadlift0.Id) },
            sequence.Select(entry => (entry.Exercise.ExerciseId, entry.Set.Id)));
    }

    private static WorkoutSet Set(int order) => new() { Id = Guid.NewGuid(), Order = order };

    private static WorkoutExercise Exercise(Guid exerciseId, int order, params WorkoutSet[] sets)
        => new() { ExerciseId = exerciseId, Order = order, Sets = sets.ToList() };

    private static Workout Workout(params WorkoutExercise[] exercises)
        => new() { Name = "Full body", WorkoutExercises = exercises.ToList() };
}
