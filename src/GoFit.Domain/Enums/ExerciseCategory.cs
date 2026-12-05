namespace GoFit.Domain.Enums;

// Starts at 1 so a missing value (0) is rejected by validation.
public enum ExerciseCategory
{
    Strength = 1,
    Cardio,
    Mobility,
    Plyometric
}
