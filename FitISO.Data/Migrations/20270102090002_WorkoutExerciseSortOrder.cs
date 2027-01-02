using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitISO.Data.Migrations;

/// <inheritdoc />
public partial class _20270102090002_WorkoutExerciseSortOrder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SortOrder",
            table: "WorkoutExercises",
            type: "INTEGER",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SortOrder",
            table: "WorkoutExercises");
    }
}
