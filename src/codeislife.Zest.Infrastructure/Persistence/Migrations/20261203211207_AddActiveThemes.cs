using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203211207_AddActiveThemes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ActiveThemes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                ThemeId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActiveThemes", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ActiveThemes");
    }
}
