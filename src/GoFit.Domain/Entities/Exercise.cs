using GoFit.Domain.Common;
using GoFit.Domain.Enums;

namespace GoFit.Domain.Entities;
public class Exercise : BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public MuscleGroup PrimaryMuscleGroup { get; set; }
    public ExerciseCategory Category { get; set; }
    public List<MuscleGroup> SecondaryMuscleGroups { get; set; } = [];

    /// <summary>Ordered steps.</summary>
    public List<string> Instructions { get; set; } = [];

    /// <summary>Tips and common mistakes.</summary>
    public List<string> Tips { get; set; } = [];
}
