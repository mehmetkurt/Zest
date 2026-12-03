using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using codeislife.Zest.Infrastructure.Persistence;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
[DbContext(typeof(ZestDbContext))]
[Migration("20261203234500_AddFormsNotifySettings")]
public partial class _20261203234500_AddFormsNotifySettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FormsNotifySettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                DocumentJson = table.Column<string>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormsNotifySettings", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FormsNotifySettings");
    }
}
