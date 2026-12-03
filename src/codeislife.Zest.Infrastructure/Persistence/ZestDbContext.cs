using codeislife.Zest.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence;

public sealed class ZestDbContext(DbContextOptions<ZestDbContext> options) : DbContext(options)
{
    public DbSet<DynamicPageRecord> Pages => Set<DynamicPageRecord>();
    public DbSet<PageRevisionRecord> PageRevisions => Set<PageRevisionRecord>();
    public DbSet<MediaAssetRecord> MediaAssets => Set<MediaAssetRecord>();
    public DbSet<FormDefinitionRecord> FormDefinitions => Set<FormDefinitionRecord>();
    public DbSet<FormSubmissionRecord> FormSubmissions => Set<FormSubmissionRecord>();
    public DbSet<ContentTypeRecord> ContentTypes => Set<ContentTypeRecord>();
    public DbSet<CatalogEntryRecord> CatalogEntries => Set<CatalogEntryRecord>();
    public DbSet<PaneAssignmentRecord> PaneAssignments => Set<PaneAssignmentRecord>();
    public DbSet<ActiveThemeRecord> ActiveThemes => Set<ActiveThemeRecord>();
    public DbSet<SiteSettingsRecord> SiteSettings => Set<SiteSettingsRecord>();
    public DbSet<FormsNotifySettingsRecord> FormsNotifySettings => Set<FormsNotifySettingsRecord>();
    public DbSet<MigrationLedgerRecord> MigrationLedger => Set<MigrationLedgerRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DynamicPageRecord>(entity =>
        {
            entity.ToTable("Pages");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.Status).HasMaxLength(32).IsRequired();
            entity.Property(x => x.DraftJson).IsRequired();
            entity.HasMany(x => x.Revisions)
                .WithOne(x => x.Page!)
                .HasForeignKey(x => x.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PageRevisionRecord>(entity =>
        {
            entity.ToTable("PageRevisions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(256).IsRequired();
            entity.Property(x => x.SnapshotJson).IsRequired();
            entity.HasIndex(x => new { x.PageId, x.Number }).IsUnique();
        });

        modelBuilder.Entity<MediaAssetRecord>(entity =>
        {
            entity.ToTable("MediaAssets");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FileName).HasMaxLength(512).IsRequired();
            entity.Property(x => x.ContentType).HasMaxLength(256).IsRequired();
            entity.Property(x => x.BlobPath).HasMaxLength(1024).IsRequired();
            entity.HasIndex(x => x.CreatedAtUtc);
        });

        modelBuilder.Entity<FormDefinitionRecord>(entity =>
        {
            entity.ToTable("FormDefinitions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.FieldsJson).IsRequired();
        });

        modelBuilder.Entity<FormSubmissionRecord>(entity =>
        {
            entity.ToTable("FormSubmissions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FormSlug).HasMaxLength(256).IsRequired();
            entity.Property(x => x.ValuesJson).IsRequired();
            entity.HasIndex(x => x.FormId);
            entity.HasIndex(x => x.SubmittedAtUtc);
        });

        modelBuilder.Entity<ContentTypeRecord>(entity =>
        {
            entity.ToTable("ContentTypes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Alias).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.Alias).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(256).IsRequired();
            entity.Property(x => x.CatalogJson).IsRequired();
        });

        modelBuilder.Entity<CatalogEntryRecord>(entity =>
        {
            entity.ToTable("CatalogEntries");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ContentTypeAlias).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Title).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => new { x.ContentTypeAlias, x.Slug }).IsUnique();
            entity.HasIndex(x => x.ContentTypeAlias);
            entity.Property(x => x.ValuesJson).IsRequired();
        });

        modelBuilder.Entity<PaneAssignmentRecord>(entity =>
        {
            entity.ToTable("PaneAssignments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ZoneId).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.ZoneId);
            entity.Property(x => x.WidgetType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.ConfigJson);
            entity.Property(x => x.SortOrder);
        });

        modelBuilder.Entity<ActiveThemeRecord>(entity =>
        {
            entity.ToTable("ActiveThemes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.ThemeId).HasMaxLength(256).IsRequired();
            entity.Property(x => x.UpdatedAtUtc);
        });

        modelBuilder.Entity<SiteSettingsRecord>(entity =>
        {
            entity.ToTable("SiteSettings");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.DocumentJson).IsRequired();
            entity.Property(x => x.UpdatedAtUtc);
        });

        modelBuilder.Entity<FormsNotifySettingsRecord>(entity =>
        {
            entity.ToTable("FormsNotifySettings");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.DocumentJson).IsRequired();
            entity.Property(x => x.UpdatedAtUtc);
        });

        modelBuilder.Entity<MigrationLedgerRecord>(entity =>
        {
            entity.ToTable("MigrationLedger");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasMaxLength(128);
            entity.Property(x => x.Version).HasMaxLength(64).IsRequired();
        });
    }
}
