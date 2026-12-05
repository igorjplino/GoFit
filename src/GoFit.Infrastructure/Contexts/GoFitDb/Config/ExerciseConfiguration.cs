using GoFit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoFit.Infrastructure.Contexts.Config;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.ToTable("Exercises");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedOnAdd();

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.Description)
            .HasMaxLength(300);

        builder.Property(o => o.PrimaryMuscleGroup)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.Category)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Lists are stored as JSON arrays; muscle groups by name.
        builder.PrimitiveCollection(o => o.SecondaryMuscleGroups)
            .ElementType()
            .HasConversion<string>();

        builder.PrimitiveCollection(o => o.Instructions);

        builder.PrimitiveCollection(o => o.Tips);
    }
}
