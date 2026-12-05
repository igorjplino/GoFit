using GoFit.Domain.Entities;
using GoFit.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GoFit.Infrastructure.Contexts.GoFitDb;

public static class GoFitDbContextInitialise
{
    public static GoFitDbContext ApplyMigration(this GoFitDbContext context)
    {
        context.Database.Migrate();

        return context;
    }

    public static GoFitDbContext Seed(this GoFitDbContext context)
    {
        // Default data for tests
        if (!context.Exercises.Any())
        {
            context.Exercises.AddRange(new List<Exercise>
            {
                new Exercise
                {
                    Name = "Arnold Press",
                    Description = "Seated dumbbell shoulder press with a rotation that works all three heads of the delts.",
                    PrimaryMuscleGroup = MuscleGroup.Shoulders,
                    Category = ExerciseCategory.Strength,
                    SecondaryMuscleGroups = [MuscleGroup.Triceps],
                    Instructions =
                    [
                        "Sit on a bench with back support, holding dumbbells at chest height, palms facing you.",
                        "Press the dumbbells up while rotating your palms to face forward.",
                        "Finish with arms extended overhead without locking the elbows.",
                        "Lower slowly, reversing the rotation back to the start."
                    ],
                    Tips =
                    [
                        "Keep your back against the bench; don't arch to push the weight.",
                        "Rotate smoothly through the whole press, not just at the top."
                    ]
                },
                new Exercise
                {
                    Name = "Alternating Dumbbell Bicep Curls",
                    Description = "Standing curl, one arm at a time, for biceps size and strength.",
                    PrimaryMuscleGroup = MuscleGroup.Biceps,
                    Category = ExerciseCategory.Strength,
                    SecondaryMuscleGroups = [MuscleGroup.Forearms],
                    Instructions =
                    [
                        "Stand tall with a dumbbell in each hand, arms by your sides, palms facing forward.",
                        "Curl one dumbbell toward your shoulder, keeping the elbow pinned to your side.",
                        "Squeeze at the top, then lower under control.",
                        "Repeat with the other arm."
                    ],
                    Tips =
                    [
                        "Don't swing your torso to lift the weight.",
                        "Lower the dumbbell all the way for a full range of motion."
                    ]
                },
                new Exercise
                {
                    Name = "Barbell Bench Press",
                    Description = "The classic horizontal press for chest strength.",
                    PrimaryMuscleGroup = MuscleGroup.Chest,
                    Category = ExerciseCategory.Strength,
                    SecondaryMuscleGroups = [MuscleGroup.Triceps, MuscleGroup.Shoulders],
                    Instructions =
                    [
                        "Lie on the bench with your eyes under the bar and feet flat on the floor.",
                        "Grip the bar slightly wider than shoulder width and unrack it over your chest.",
                        "Lower the bar to mid-chest with elbows at about 45 degrees.",
                        "Press the bar back up until your arms are straight.",
                        "Rack the bar after the last rep."
                    ],
                    Tips =
                    [
                        "Keep your shoulder blades squeezed together and down.",
                        "Don't bounce the bar off your chest.",
                        "Use a spotter or safety arms when going heavy."
                    ]
                },
                new Exercise
                {
                    Name = "Bench Dips",
                    Description = "Bodyweight triceps exercise using a bench behind you.",
                    PrimaryMuscleGroup = MuscleGroup.Triceps,
                    Category = ExerciseCategory.Strength,
                    SecondaryMuscleGroups = [MuscleGroup.Chest, MuscleGroup.Shoulders],
                    Instructions =
                    [
                        "Sit on the edge of a bench, hands beside your hips, fingers forward.",
                        "Slide your hips off the bench with legs extended in front of you.",
                        "Bend your elbows to lower your body until your upper arms are about parallel to the floor.",
                        "Push through your palms to straighten your arms."
                    ],
                    Tips =
                    [
                        "Keep your back close to the bench.",
                        "Stop if you feel pain in the front of your shoulders; don't go too deep."
                    ]
                },
                new Exercise
                {
                    Name = "Pull Ups",
                    Description = "Bodyweight vertical pull for a wide, strong back.",
                    PrimaryMuscleGroup = MuscleGroup.Back,
                    Category = ExerciseCategory.Strength,
                    SecondaryMuscleGroups = [MuscleGroup.Biceps, MuscleGroup.Forearms],
                    Instructions =
                    [
                        "Hang from the bar with an overhand grip slightly wider than your shoulders.",
                        "Pull your shoulder blades down, then pull your chest toward the bar.",
                        "Go up until your chin clears the bar.",
                        "Lower yourself to a full hang under control."
                    ],
                    Tips =
                    [
                        "Avoid kipping or swinging your legs.",
                        "Use a resistance band for assistance until you can do full reps."
                    ]
                }
            });

            context.SaveChanges();
        }

        return context;
    }
}
