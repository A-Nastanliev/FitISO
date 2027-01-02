using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitISO.Data.Migrations;

/// <inheritdoc />
public partial class _20270101235154_TemplateSortOrder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SortOrder",
            table: "Workouts",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.Sql("UPDATE Workouts SET SortOrder = Id WHERE StartTime IS NULL AND EndTime IS NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SortOrder",
            table: "Workouts");
    }
}
