using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203192618_AddCatalogEntries : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CatalogEntries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ContentTypeAlias = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
                ValuesJson = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CatalogEntries", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CatalogEntries_ContentTypeAlias",
            table: "CatalogEntries",
            column: "ContentTypeAlias");

        migrationBuilder.CreateIndex(
            name: "IX_CatalogEntries_ContentTypeAlias_Slug",
            table: "CatalogEntries",
            columns: new[] { "ContentTypeAlias", "Slug" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CatalogEntries");
    }
}
