using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Updates;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Updates;

public sealed class DiskBackupServiceTests
{
    [Fact]
    public async Task CreateBackup_writes_database_blob_and_content_files()
    {
        using var roots = new TempRoots();
        await using var harness = await DiskBackupHarness.CreateAsync(roots);

        var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
        var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
        var blobs = harness.Services.GetRequiredService<IBlobStorage>();

        var page = DynamicPage.Create("Backup Page", "backup-page");
        page.SaveDraft("Backup Page", "backup-page", BuildCanvas("text", "{\"body\":\"hello\"}"));
        await pages.AddAsync(page);

        var asset = MediaAsset.Create("note.txt", "text/plain", 5, title: "Note");
        await media.AddAsync(asset);
        await using (var write = new MemoryStream("hello"u8.ToArray()))
            await blobs.WriteAsync(asset.BlobPath, write);

        var backup = harness.Services.GetRequiredService<IBackupService>();
        var result = await backup.CreateBackupAsync();

        Assert.True(result.Succeeded, result.Error);
        Assert.NotNull(result.Location);
        Assert.True(Directory.Exists(result.Location));
        Assert.Contains(result.Artifacts, a => a.Kind == "database" && File.Exists(a.Location));
        Assert.Contains(result.Artifacts, a => a.Kind == "blob" && Directory.Exists(a.Location));
        Assert.Contains(result.Artifacts, a => a.Kind == "content" && File.Exists(a.Location));

        var contentJson = await File.ReadAllTextAsync(
            result.Artifacts.Single(a => a.Kind == "content").Location);
        Assert.Contains("backup-page", contentJson, StringComparison.Ordinal);
        Assert.Contains("note.txt", contentJson, StringComparison.Ordinal);

        var blobBackup = Path.Combine(
            result.Artifacts.Single(a => a.Kind == "blob").Location,
            asset.BlobPath.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(blobBackup));
        Assert.Equal("hello"u8.ToArray(), await File.ReadAllBytesAsync(blobBackup));
    }

    [Fact]
    public async Task Restore_roundtrip_restores_db_and_blob_bytes()
    {
        using var roots = new TempRoots();
        await using var harness = await DiskBackupHarness.CreateAsync(roots);

        var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
        var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
        var blobs = harness.Services.GetRequiredService<IBlobStorage>();

        var page = DynamicPage.Create("Roundtrip", "roundtrip");
        page.SaveDraft("Roundtrip", "roundtrip", BuildCanvas("heading", "{\"t\":1}"));
        await pages.AddAsync(page);

        var asset = MediaAsset.Create("payload.bin", "application/octet-stream", 7);
        await media.AddAsync(asset);
        var payload = "restore!"u8.ToArray();
        await using (var write = new MemoryStream(payload))
            await blobs.WriteAsync(asset.BlobPath, write);

        var backup = harness.Services.GetRequiredService<IBackupService>();
        var created = await backup.CreateBackupAsync();
        Assert.True(created.Succeeded, created.Error);

        // Mutate live state
        page.SaveDraft("Mutated", "roundtrip", BuildCanvas("text", "{\"t\":2}"));
        await pages.UpdateAsync(page);
        await media.DeleteAsync(asset.Id);
        await blobs.DeleteAsync(asset.BlobPath);

        Assert.Null(await media.GetByIdAsync(asset.Id));
        Assert.False(await blobs.ExistsAsync(asset.BlobPath));
        var mutated = await pages.GetByIdAsync(page.Id);
        Assert.Equal("Mutated", mutated!.Title);

        var restored = await backup.RestoreAsync(created.Location!);
        Assert.True(restored.Succeeded, restored.Error);

        // Fresh repo reads after SQLite restore
        var pagesAfter = harness.Services.GetRequiredService<IDynamicPageRepository>();
        var mediaAfter = harness.Services.GetRequiredService<IMediaAssetRepository>();
        var blobsAfter = harness.Services.GetRequiredService<IBlobStorage>();

        var pageAfter = await pagesAfter.GetByIdAsync(page.Id);
        Assert.NotNull(pageAfter);
        Assert.Equal("Roundtrip", pageAfter!.Title);
        Assert.Equal("heading", pageAfter.Draft.Rows[0].Cells[0].Widgets[0].Type);

        var mediaAfterAsset = await mediaAfter.GetByIdAsync(asset.Id);
        Assert.NotNull(mediaAfterAsset);
        Assert.True(await blobsAfter.ExistsAsync(asset.BlobPath));
        await using var read = await blobsAfter.OpenReadAsync(asset.BlobPath);
        Assert.NotNull(read);
        using var ms = new MemoryStream();
        await read!.CopyToAsync(ms);
        Assert.Equal(payload, ms.ToArray());
    }

    [Fact]
    public async Task Restore_missing_location_fails()
    {
        using var roots = new TempRoots();
        await using var harness = await DiskBackupHarness.CreateAsync(roots);
        var backup = harness.Services.GetRequiredService<IBackupService>();

        var result = await backup.RestoreAsync(Path.Combine(roots.BackupRoot, "missing-bak"));
        Assert.False(result.Succeeded);
        Assert.Contains("bulunamadı", result.Error ?? string.Empty, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logical_provider_backup_writes_json_and_roundtrips()
    {
        using var roots = new TempRoots();
        await using var harness = await DiskBackupHarness.CreateAsync(
            roots,
            backupProviderOverride: "PostgreSql");

        var disk = Assert.IsType<DiskBackupService>(harness.Services.GetRequiredService<IBackupService>());
        Assert.Equal(ZestPersistenceProvider.PostgreSql, disk.PersistenceProvider);

        var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
        var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
        var blobs = harness.Services.GetRequiredService<IBlobStorage>();

        var page = DynamicPage.Create("Logical", "logical-page");
        page.SaveDraft("Logical", "logical-page", BuildCanvas("text", "{\"body\":\"pg\"}"));
        await pages.AddAsync(page);

        var asset = MediaAsset.Create("pg.txt", "text/plain", 2, title: "PG");
        await media.AddAsync(asset);
        await using (var write = new MemoryStream("pg"u8.ToArray()))
            await blobs.WriteAsync(asset.BlobPath, write);

        var created = await disk.CreateBackupAsync();
        Assert.True(created.Succeeded, created.Error);
        var dbArtifact = created.Artifacts.Single(a => a.Kind == "database");
        Assert.EndsWith("logical-export.json", dbArtifact.Location, StringComparison.Ordinal);
        Assert.True(File.Exists(dbArtifact.Location));
        Assert.True(File.Exists(Path.Combine(Path.GetDirectoryName(dbArtifact.Location)!, "provider.json")));

        page.SaveDraft("MutatedLogical", "logical-page", BuildCanvas("text", "{\"body\":\"x\"}"));
        await pages.UpdateAsync(page);
        await media.DeleteAsync(asset.Id);
        await blobs.DeleteAsync(asset.BlobPath);

        var restored = await disk.RestoreAsync(created.Location!);
        Assert.True(restored.Succeeded, restored.Error);

        var pageAfter = await pages.GetByIdAsync(page.Id);
        Assert.NotNull(pageAfter);
        Assert.Equal("Logical", pageAfter!.Title);
        Assert.NotNull(await media.GetByIdAsync(asset.Id));
        Assert.True(await blobs.ExistsAsync(asset.BlobPath));
    }

    private static PageCanvas BuildCanvas(string type, string config)
    {
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget { Type = type, ConfigJson = config });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        return canvas;
    }

    private sealed class TempRoots : IDisposable
    {
        public string Root { get; } =
            Path.Combine(Path.GetTempPath(), "zest-disk-bak-" + Guid.NewGuid().ToString("N"));

        public string DbPath => Path.Combine(Root, "zest.db");
        public string BlobRoot => Path.Combine(Root, "blobs");
        public string BackupRoot => Path.Combine(Root, "backups");

        public TempRoots()
        {
            Directory.CreateDirectory(Root);
            Directory.CreateDirectory(BlobRoot);
            Directory.CreateDirectory(BackupRoot);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Root))
                    Directory.Delete(Root, recursive: true);
            }
            catch (IOException)
            {
                // best-effort
            }
        }
    }

    private sealed class DiskBackupHarness : IAsyncDisposable
    {
        public required ServiceProvider Services { get; init; }

        public static async Task<DiskBackupHarness> CreateAsync(
            TempRoots roots,
            string? backupProviderOverride = null)
        {
            var connectionString = $"Data Source={roots.DbPath}";
            var values = new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = connectionString,
                ["Zest:BlobStorage:RootPath"] = roots.BlobRoot,
                ["Zest:Backup:RootPath"] = roots.BackupRoot,
                ["Zest:Persistence:Provider"] = "Sqlite"
            };
            if (!string.IsNullOrWhiteSpace(backupProviderOverride))
                values["Zest:Backup:Provider"] = backupProviderOverride;

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(values)
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(config);
            services.AddLogging();
            services.AddZestInfrastructureStubs(includeInMemoryLedger: false, includeInMemoryBlob: false);
            services.AddZestDiskBlobStorage(config, rootPath: roots.BlobRoot);
            services.AddZestDiskBackup(config, rootPath: roots.BackupRoot, connectionString: connectionString);
            services.AddZestPersistence(config, connectionString);

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.MigrateAsync();
            }

            // Ensure DiskBackupService is the registered IBackupService
            Assert.IsType<DiskBackupService>(provider.GetRequiredService<IBackupService>());

            return new DiskBackupHarness { Services = provider };
        }

        public async ValueTask DisposeAsync() => await Services.DisposeAsync();
    }
}
