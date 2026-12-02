using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoFit.Infrastructure.Contexts.GoFitDb.Migrations
{
    /// <inheritdoc />
    public partial class AddExerciseToWorkoutSetTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ExerciseId",
                table: "WorkoutSetsTracking",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExerciseName",
                table: "WorkoutSetsTracking",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutSetsTracking_ExerciseId",
                table: "WorkoutSetsTracking",
                column: "ExerciseId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutSetsTracking_Exercises_ExerciseId",
                table: "WorkoutSetsTracking",
                column: "ExerciseId",
                principalTable: "Exercises",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutSetsTracking_Exercises_ExerciseId",
                table: "WorkoutSetsTracking");

            migrationBuilder.DropIndex(
                name: "IX_WorkoutSetsTracking_ExerciseId",
                table: "WorkoutSetsTracking");

            migrationBuilder.DropColumn(
                name: "ExerciseId",
                table: "WorkoutSetsTracking");

            migrationBuilder.DropColumn(
                name: "ExerciseName",
                table: "WorkoutSetsTracking");
        }
    }
}
