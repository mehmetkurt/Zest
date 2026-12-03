using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203180924_AddContentTypes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ContentTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Alias = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                UsesCanvas = table.Column<bool>(type: "INTEGER", nullable: false),
                IsSystem = table.Column<bool>(type: "INTEGER", nullable: false),
                CatalogJson = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContentTypes", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ContentTypes_Alias",
            table: "ContentTypes",
            column: "Alias",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ContentTypes");
    }
}
