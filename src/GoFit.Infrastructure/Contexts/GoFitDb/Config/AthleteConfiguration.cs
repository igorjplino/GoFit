using GoFit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoFit.Infrastructure.Contexts.Config;

public class AthleteConfiguration : IEntityTypeConfiguration<Athlete>
{
    public void Configure(EntityTypeBuilder<Athlete> builder)
    {
        builder.ToTable("Athletes");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedOnAdd();

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(200);

        // Matches the length of AspNetUsers.Id in the identity database.
        builder.Property(o => o.AppUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasIndex(o => o.AppUserId)
            .IsUnique();

        builder.HasMany(x => x.WorkoutPlans)
            .WithOne(x => x.Athlete)
            .HasForeignKey(x => x.AthleteId)
            .IsRequired();
    }
}
