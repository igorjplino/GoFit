using GoFit.Domain.Entities;
using GoFit.Domain.Enums;

namespace GoFit.Application.EntitiesActions.Exercises.Dtos;
public class ExerciseDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public MuscleGroup PrimaryMuscleGroup { get; set; }
    public ExerciseCategory Category { get; set; }
    public IReadOnlyList<MuscleGroup> SecondaryMuscleGroups { get; set; } = [];
    public IReadOnlyList<string> Instructions { get; set; } = [];
    public IReadOnlyList<string> Tips { get; set; } = [];

    public static ExerciseDto FromEntity(Exercise exercise) => new()
    {
        Id = exercise.Id,
        Name = exercise.Name,
        Description = exercise.Description,
        PrimaryMuscleGroup = exercise.PrimaryMuscleGroup,
        Category = exercise.Category,
        SecondaryMuscleGroups = exercise.SecondaryMuscleGroups,
        Instructions = exercise.Instructions,
        Tips = exercise.Tips
    };
}
