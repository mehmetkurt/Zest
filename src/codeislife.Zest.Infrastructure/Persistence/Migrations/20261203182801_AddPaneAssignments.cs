using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203182801_AddPaneAssignments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PaneAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ZoneId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                WidgetType = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                ConfigJson = table.Column<string>(type: "TEXT", nullable: true),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PaneAssignments", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PaneAssignments_ZoneId",
            table: "PaneAssignments",
            column: "ZoneId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PaneAssignments");
    }
}
