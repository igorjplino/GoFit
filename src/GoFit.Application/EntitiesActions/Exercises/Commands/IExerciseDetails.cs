using GoFit.Domain.Enums;

namespace GoFit.Application.EntitiesActions.Exercises.Commands;

/// <summary>The exercise fields shared by create and update, validated by ExerciseDetailsValidator.</summary>
public interface IExerciseDetails
{
    MuscleGroup PrimaryMuscleGroup { get; }
    ExerciseCategory Category { get; }
    IReadOnlyList<MuscleGroup>? SecondaryMuscleGroups { get; }
    IReadOnlyList<string>? Instructions { get; }
    IReadOnlyList<string>? Tips { get; }
}
