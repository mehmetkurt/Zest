using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace codeislife.Zest.Infrastructure.Persistence.Migrations.PostgreSql;

/// <inheritdoc />
public partial class _20261204000458_InitialPostgreSql : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ActiveThemes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                ThemeId = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActiveThemes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CatalogEntries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ContentTypeAlias = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                ValuesJson = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CatalogEntries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ContentTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Alias = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                UsesCanvas = table.Column<bool>(type: "boolean", nullable: false),
                IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                CatalogJson = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContentTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormDefinitions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                FieldsJson = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormDefinitions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormsNotifySettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                DocumentJson = table.Column<string>(type: "text", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormsNotifySettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FormSubmissions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FormId = table.Column<Guid>(type: "uuid", nullable: false),
                FormSlug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ValuesJson = table.Column<string>(type: "text", nullable: false),
                SubmittedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormSubmissions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MediaAssets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FileName = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                ContentType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                BlobPath = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                Title = table.Column<string>(type: "text", nullable: true),
                AltText = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MediaAssets", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MigrationLedger",
            columns: table => new
            {
                Id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                AppliedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MigrationLedger", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Pages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                DraftJson = table.Column<string>(type: "text", nullable: false),
                LiveJson = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                PublishedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LatestRevisionNumber = table.Column<int>(type: "integer", nullable: false),
                DraftDirtySincePublish = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PaneAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ZoneId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                WidgetType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ConfigJson = table.Column<string>(type: "text", nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PaneAssignments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SiteSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                DocumentJson = table.Column<string>(type: "text", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SiteSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PageRevisions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PageId = table.Column<Guid>(type: "uuid", nullable: false),
                Number = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                SnapshotJson = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Note = table.Column<string>(type: "text", nullable: true)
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
            name: "IX_CatalogEntries_ContentTypeAlias",
            table: "CatalogEntries",
            column: "ContentTypeAlias");

        migrationBuilder.CreateIndex(
            name: "IX_CatalogEntries_ContentTypeAlias_Slug",
            table: "CatalogEntries",
            columns: new[] { "ContentTypeAlias", "Slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ContentTypes_Alias",
            table: "ContentTypes",
            column: "Alias",
            unique: true);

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

        migrationBuilder.CreateIndex(
            name: "IX_PaneAssignments_ZoneId",
            table: "PaneAssignments",
            column: "ZoneId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ActiveThemes");

        migrationBuilder.DropTable(
            name: "CatalogEntries");

        migrationBuilder.DropTable(
            name: "ContentTypes");

        migrationBuilder.DropTable(
            name: "FormDefinitions");

        migrationBuilder.DropTable(
            name: "FormsNotifySettings");

        migrationBuilder.DropTable(
            name: "FormSubmissions");

        migrationBuilder.DropTable(
            name: "MediaAssets");

        migrationBuilder.DropTable(
            name: "MigrationLedger");

        migrationBuilder.DropTable(
            name: "PageRevisions");

        migrationBuilder.DropTable(
            name: "PaneAssignments");

        migrationBuilder.DropTable(
            name: "SiteSettings");

        migrationBuilder.DropTable(
            name: "Pages");
    }
}
