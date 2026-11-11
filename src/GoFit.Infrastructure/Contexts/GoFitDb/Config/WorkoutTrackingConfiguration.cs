using GoFit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoFit.Infrastructure.Contexts.Config;

public class WorkoutTrackingConfiguration : IEntityTypeConfiguration<WorkoutTracking>
{
    public void Configure(EntityTypeBuilder<WorkoutTracking> builder)
    {
        builder.ToTable("WorkoutsTracking");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedOnAdd();

        builder.Property(o => o.WorkoutName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(o => o.Workout)
            .WithMany()
            .HasForeignKey(o => o.WorkoutId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(o => o.Athlete)
            .WithMany()
            .HasForeignKey(o => o.AthleteId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.AthleteId)
            .IsUnique()
            .HasFilter("[EndWorkoutDate] IS NULL AND [CancelledDate] IS NULL");

        builder.HasMany(o => o.Sets)
            .WithOne(o => o.WorkoutTracking)
            .HasForeignKey(o => o.WorkoutTrackingId)
            .IsRequired();
    }
}
