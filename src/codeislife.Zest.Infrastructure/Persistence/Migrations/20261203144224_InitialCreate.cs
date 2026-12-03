using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203144224_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FormDefinitions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
                FieldsJson = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormDefinitions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormSubmissions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                FormId = table.Column<Guid>(type: "TEXT", nullable: false),
                FormSlug = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                ValuesJson = table.Column<string>(type: "TEXT", nullable: false),
                SubmittedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormSubmissions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MediaAssets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                FileName = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                ContentType = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                SizeBytes = table.Column<long>(type: "INTEGER", nullable: false),
                BlobPath = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: true),
                AltText = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MediaAssets", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MigrationLedger",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Version = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                AppliedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MigrationLedger", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Pages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                DraftJson = table.Column<string>(type: "TEXT", nullable: false),
                LiveJson = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                PublishedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                LatestRevisionNumber = table.Column<int>(type: "INTEGER", nullable: false),
                DraftDirtySincePublish = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PageRevisions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                PageId = table.Column<Guid>(type: "TEXT", nullable: false),
                Number = table.Column<int>(type: "INTEGER", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                SnapshotJson = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                Note = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PageRevisions", x => x.Id);
                table.ForeignKey(
                    name: "FK_PageRevisions_Pages_PageId",
                    column: x => x.PageId,
                    principalTable: "Pages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FormDefinitions_Slug",
            table: "FormDefinitions",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FormSubmissions_FormId",
            table: "FormSubmissions",
            column: "FormId");

        migrationBuilder.CreateIndex(
            name: "IX_FormSubmissions_SubmittedAtUtc",
            table: "FormSubmissions",
            column: "SubmittedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_MediaAssets_CreatedAtUtc",
            table: "MediaAssets",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_PageRevisions_PageId_Number",
            table: "PageRevisions",
            columns: new[] { "PageId", "Number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Pages_Slug",
            table: "Pages",
            column: "Slug",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FormDefinitions");

        migrationBuilder.DropTable(
            name: "FormSubmissions");

        migrationBuilder.DropTable(
            name: "MediaAssets");

        migrationBuilder.DropTable(
            name: "MigrationLedger");

        migrationBuilder.DropTable(
            name: "PageRevisions");

        migrationBuilder.DropTable(
            name: "Pages");
    }
}
