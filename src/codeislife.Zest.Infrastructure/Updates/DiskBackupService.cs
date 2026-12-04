using System.Text.Json;
using System.Text.Json.Serialization;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Persistence.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>
/// Dosya tabanlı yedek — provider-aware DB + disk blob + içerik export (yalnızca SQL yetmez).
/// Sqlite: dosya <c>BackupDatabase</c>; Postgres/Mongo: logical JSON. Restore gerçek. Kör auto-update yok.
/// </summary>
public sealed class DiskBackupService : IBackupService
{
    public const string SqliteArtifactName = "zest.db";
    public const string LogicalArtifactName = "logical-export.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };

    private readonly string _backupRoot;
    private readonly string _blobRoot;
    private readonly ZestPersistenceProvider _provider;
    private readonly IZestDatabaseBackupStrategy _databaseStrategy;
    private readonly IDynamicPageRepository? _pages;
    private readonly IMediaAssetRepository? _media;
    private readonly IFormDefinitionRepository? _forms;
    private readonly IFormSubmissionRepository? _submissions;
    private readonly IContentTypeRepository? _contentTypes;
    private string? _pendingContentExportPath;

    public DiskBackupService(
        IOptions<ZestBackupOptions> backupOptions,
        IOptions<ZestBlobStorageOptions> blobOptions,
        IConfiguration? configuration = null,
        IDynamicPageRepository? pages = null,
        IMediaAssetRepository? media = null,
        IFormDefinitionRepository? forms = null,
        IFormSubmissionRepository? submissions = null,
        IContentTypeRepository? contentTypes = null)
    {
        ArgumentNullException.ThrowIfNull(backupOptions);
        ArgumentNullException.ThrowIfNull(blobOptions);

        var backupConfigured = string.IsNullOrWhiteSpace(backupOptions.Value.RootPath)
            ? "zest-backups"
            : backupOptions.Value.RootPath.Trim();
        _backupRoot = Path.GetFullPath(backupConfigured);

        var blobConfigured = string.IsNullOrWhiteSpace(blobOptions.Value.RootPath)
            ? "zest-blobs"
            : blobOptions.Value.RootPath.Trim();
        _blobRoot = Path.GetFullPath(blobConfigured);

        var connectionString = ResolveConnectionString(backupOptions.Value, configuration);
        _provider = ResolveProvider(backupOptions.Value, configuration);
        _pages = pages;
        _media = media;
        _forms = forms;
        _submissions = submissions;
        _contentTypes = contentTypes;
        _databaseStrategy = CreateStrategy(_provider, connectionString);
    }

    /// <summary>Çözülmüş yedek kök dizini (test / teşhis).</summary>
    public string BackupRootPath => _backupRoot;

    /// <summary>Aktif DB backup provider (test / teşhis).</summary>
    public ZestPersistenceProvider PersistenceProvider => _provider;

    public async Task<BackupResult> CreateBackupAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var id = $"bak_{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}";
        var location = Path.Combine(_backupRoot, id);
        var databaseDir = Path.Combine(location, "database");
        var blobDir = Path.Combine(location, "blob");
        var contentDir = Path.Combine(location, "content");
        var contentPath = Path.Combine(contentDir, "content-export.json");
        var databasePath = Path.Combine(databaseDir, _databaseStrategy.ArtifactFileName);

        try
        {
            Directory.CreateDirectory(databaseDir);
            Directory.CreateDirectory(blobDir);
            Directory.CreateDirectory(contentDir);

            // Content first — logical strategy copies it into database/.
            var contentBytes = await WriteContentExportAsync(contentPath, cancellationToken)
                .ConfigureAwait(false);
            _pendingContentExportPath = contentPath;

            await _databaseStrategy.BackupAsync(databasePath, cancellationToken).ConfigureAwait(false);
            _pendingContentExportPath = null;

            var blobBytes = await CopyDirectoryAsync(_blobRoot, blobDir, cancellationToken)
                .ConfigureAwait(false);

            var dbInfo = new FileInfo(databasePath);
            var artifacts = new BackupArtifact[]
            {
                new("database", databasePath, dbInfo.Exists ? dbInfo.Length : 0),
                new("blob", blobDir, blobBytes),
                new("content", contentPath, contentBytes)
            };

            await WriteManifestAsync(location, id, _provider, artifacts, cancellationToken)
                .ConfigureAwait(false);

            return new BackupResult(true, location, artifacts, null);
        }
        catch (Exception ex)
        {
            _pendingContentExportPath = null;
            TryDeleteDirectory(location);
            return new BackupResult(false, location, [], $"Backup başarısız: {ex.Message}");
        }
    }

    public async Task<BackupResult> RestoreAsync(string location, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(location);
        cancellationToken.ThrowIfCancellationRequested();

        var root = Path.GetFullPath(location.Trim());
        if (!Directory.Exists(root))
        {
            return new BackupResult(false, root, [], $"Backup bulunamadı: {root}");
        }

        var sqlitePath = Path.Combine(root, "database", SqliteArtifactName);
        var logicalPath = Path.Combine(root, "database", LogicalArtifactName);
        var contentPath = Path.Combine(root, "content", "content-export.json");
        var blobDir = Path.Combine(root, "blob");

        var hasSqlite = File.Exists(sqlitePath);
        var hasLogical = File.Exists(logicalPath);
        if ((!hasSqlite && !hasLogical) || !Directory.Exists(blobDir) || !File.Exists(contentPath))
        {
            return new BackupResult(
                false,
                root,
                [],
                "Backup eksik artifact içeriyor (database + blob + content gerekli).");
        }

        try
        {
            if (hasSqlite && _provider == ZestPersistenceProvider.Sqlite)
            {
                await _databaseStrategy.RestoreAsync(sqlitePath, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                var importPath = hasLogical ? logicalPath : contentPath;
                await _databaseStrategy.RestoreAsync(importPath, cancellationToken).ConfigureAwait(false);
                await RestoreLogicalContentAsync(importPath, cancellationToken).ConfigureAwait(false);
            }

            var blobBytes = await RestoreBlobDirectoryAsync(blobDir, cancellationToken)
                .ConfigureAwait(false);

            var dbPath = hasSqlite ? sqlitePath : logicalPath;
            var dbInfo = new FileInfo(dbPath);
            var contentInfo = new FileInfo(contentPath);
            var artifacts = new BackupArtifact[]
            {
                new("database", dbPath, dbInfo.Length),
                new("blob", blobDir, blobBytes),
                new("content", contentPath, contentInfo.Length)
            };

            return new BackupResult(true, root, artifacts, null);
        }
        catch (Exception ex)
        {
            return new BackupResult(false, root, [], $"Restore başarısız: {ex.Message}");
        }
    }

    private IZestDatabaseBackupStrategy CreateStrategy(
        ZestPersistenceProvider provider,
        string connectionString) =>
        provider switch
        {
            ZestPersistenceProvider.Sqlite => new SqliteFileDatabaseBackupStrategy(connectionString),
            ZestPersistenceProvider.PostgreSql or ZestPersistenceProvider.MongoDb =>
                new LogicalJsonDatabaseBackupStrategy(
                    provider,
                    ct =>
                    {
                        if (string.IsNullOrWhiteSpace(_pendingContentExportPath))
                            return Task.FromException<string>(
                                new InvalidOperationException("Content export path not prepared."));
                        return Task.FromResult(_pendingContentExportPath);
                    }),
            _ => throw new NotSupportedException($"Unknown backup provider '{provider}'.")
        };

    private async Task RestoreLogicalContentAsync(string exportPath, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            exportPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 64 * 1024,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        var export = await JsonSerializer.DeserializeAsync<ContentExportDto>(stream, JsonOptions, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Logical export JSON boş veya geçersiz.");

        if (_media is not null)
        {
            foreach (var existing in await _media.ListAsync(cancellationToken).ConfigureAwait(false))
                await _media.DeleteAsync(existing.Id, cancellationToken).ConfigureAwait(false);

            foreach (var dto in export.Media)
            {
                var asset = MediaAsset.Rehydrate(
                    dto.Id,
                    dto.FileName,
                    dto.ContentType,
                    dto.SizeBytes,
                    dto.BlobPath,
                    dto.Title,
                    dto.AltText,
                    dto.CreatedAtUtc,
                    dto.UpdatedAtUtc);
                await _media.AddAsync(asset, cancellationToken).ConfigureAwait(false);
            }
        }

        if (_forms is not null)
        {
            foreach (var existing in await _forms.ListAsync(cancellationToken).ConfigureAwait(false))
            {
                if (_submissions is not null)
                    await _submissions.DeleteByFormIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
                await _forms.DeleteAsync(existing.Id, cancellationToken).ConfigureAwait(false);
            }

            foreach (var dto in export.Forms)
            {
                var (fields, steps) = PersistenceJson.DeserializeFormSchema(dto.FieldsJson);
                var form = FormDefinition.Rehydrate(
                    dto.Id,
                    dto.Name,
                    dto.Slug,
                    dto.Description,
                    dto.IsPublished,
                    dto.CreatedAtUtc,
                    dto.UpdatedAtUtc,
                    fields,
                    steps);
                await _forms.AddAsync(form, cancellationToken).ConfigureAwait(false);
            }

            if (_submissions is not null)
            {
                foreach (var dto in export.FormSubmissions)
                {
                    var submission = FormSubmission.Create(
                        dto.FormId,
                        dto.FormSlug,
                        PersistenceJson.DeserializeValues(dto.ValuesJson),
                        id: dto.Id,
                        utcNow: dto.SubmittedAtUtc);
                    await _submissions.AddAsync(submission, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        if (_contentTypes is not null)
        {
            foreach (var existing in await _contentTypes.ListAsync(cancellationToken).ConfigureAwait(false))
                await _contentTypes.DeleteAsync(existing.Id, cancellationToken).ConfigureAwait(false);

            foreach (var dto in export.ContentTypes)
            {
                var type = ContentTypeDefinition.Rehydrate(
                    dto.Id,
                    dto.Alias,
                    dto.Name,
                    dto.Description,
                    dto.UsesCanvas,
                    dto.IsSystem,
                    dto.CreatedAtUtc,
                    dto.UpdatedAtUtc,
                    PersistenceJson.DeserializeContentTypeCatalog(dto.CatalogJson));
                await _contentTypes.AddAsync(type, cancellationToken).ConfigureAwait(false);
            }
        }

        if (_pages is not null)
        {
            foreach (var dto in export.Pages)
            {
                if (!Enum.TryParse<PagePublicationStatus>(dto.Status, ignoreCase: true, out var status))
                    status = PagePublicationStatus.Draft;

                var revisions = dto.Revisions.Select(r => new PageRevision
                {
                    Id = r.Id,
                    PageId = dto.Id,
                    Number = r.Number,
                    Title = r.Title,
                    Slug = r.Slug,
                    Snapshot = PersistenceJson.DeserializeCanvas(r.SnapshotJson),
                    CreatedAtUtc = r.CreatedAtUtc,
                    Note = r.Note
                }).ToList();

                var page = DynamicPage.Rehydrate(
                    id: dto.Id,
                    title: dto.Title,
                    slug: dto.Slug,
                    status: status,
                    draft: PersistenceJson.DeserializeCanvas(dto.DraftJson),
                    live: dto.LiveJson is null ? null : PersistenceJson.DeserializeCanvas(dto.LiveJson),
                    createdAtUtc: dto.CreatedAtUtc,
                    updatedAtUtc: dto.UpdatedAtUtc,
                    publishedAtUtc: dto.PublishedAtUtc,
                    latestRevisionNumber: dto.LatestRevisionNumber,
                    draftDirtySincePublish: false,
                    revisions: revisions);

                var existing = await _pages.GetByIdAsync(dto.Id, cancellationToken).ConfigureAwait(false);
                if (existing is null)
                    await _pages.AddAsync(page, cancellationToken).ConfigureAwait(false);
                else
                    await _pages.UpdateAsync(page, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task<long> RestoreBlobDirectoryAsync(string backupBlobDir, CancellationToken cancellationToken)
    {
        if (Directory.Exists(_blobRoot))
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(_blobRoot))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (Directory.Exists(entry))
                    Directory.Delete(entry, recursive: true);
                else
                    File.Delete(entry);
            }
        }

        return await CopyDirectoryAsync(backupBlobDir, _blobRoot, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<long> WriteContentExportAsync(string contentPath, CancellationToken cancellationToken)
    {
        var pages = _pages is null
            ? []
            : (await _pages.ListAsync(cancellationToken).ConfigureAwait(false))
                .Select(ToPageDto)
                .ToList();

        var media = _media is null
            ? []
            : (await _media.ListAsync(cancellationToken).ConfigureAwait(false))
                .Select(ToMediaDto)
                .ToList();

        var forms = _forms is null
            ? []
            : (await _forms.ListAsync(cancellationToken).ConfigureAwait(false)).ToList();

        var formDtos = forms.Select(ToFormDto).ToList();
        var submissionDtos = new List<FormSubmissionExportDto>();
        if (_submissions is not null)
        {
            foreach (var form in forms)
            {
                var items = await _submissions.ListByFormIdAsync(form.Id, cancellationToken)
                    .ConfigureAwait(false);
                submissionDtos.AddRange(items.Select(ToSubmissionDto));
            }
        }

        var contentTypes = _contentTypes is null
            ? []
            : (await _contentTypes.ListAsync(cancellationToken).ConfigureAwait(false))
                .Select(ToContentTypeDto)
                .ToList();

        var export = new ContentExportDto
        {
            ExportedAtUtc = DateTimeOffset.UtcNow,
            Pages = pages,
            Media = media,
            Forms = formDtos,
            FormSubmissions = submissionDtos,
            ContentTypes = contentTypes
        };

        await using var stream = new FileStream(
            contentPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 64 * 1024,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        await JsonSerializer.SerializeAsync(stream, export, JsonOptions, cancellationToken)
            .ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
        return new FileInfo(contentPath).Length;
    }

    private static async Task WriteManifestAsync(
        string location,
        string id,
        ZestPersistenceProvider provider,
        IReadOnlyList<BackupArtifact> artifacts,
        CancellationToken cancellationToken)
    {
        var manifest = new
        {
            id,
            provider = provider.ToString(),
            createdAtUtc = DateTimeOffset.UtcNow,
            artifacts = artifacts.Select(a => new { a.Kind, a.Location, a.SizeBytes })
        };
        var path = Path.Combine(location, "manifest.json");
        await using var stream = new FileStream(
            path,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 8 * 1024,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        await JsonSerializer.SerializeAsync(stream, manifest, JsonOptions, cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task<long> CopyDirectoryAsync(
        string sourceDir,
        string destDir,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(destDir);
        if (!Directory.Exists(sourceDir))
            return 0;

        long total = 0;
        foreach (var dir in Directory.EnumerateDirectories(sourceDir, "*", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var relative = Path.GetRelativePath(sourceDir, dir);
            Directory.CreateDirectory(Path.Combine(destDir, relative));
        }

        foreach (var file in Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var relative = Path.GetRelativePath(sourceDir, file);
            var dest = Path.Combine(destDir, relative);
            var destParent = Path.GetDirectoryName(dest);
            if (!string.IsNullOrEmpty(destParent))
                Directory.CreateDirectory(destParent);

            await using (var src = new FileStream(
                             file,
                             FileMode.Open,
                             FileAccess.Read,
                             FileShare.ReadWrite,
                             bufferSize: 64 * 1024,
                             options: FileOptions.Asynchronous | FileOptions.SequentialScan))
            await using (var dst = new FileStream(
                             dest,
                             FileMode.Create,
                             FileAccess.Write,
                             FileShare.None,
                             bufferSize: 64 * 1024,
                             options: FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await src.CopyToAsync(dst, cancellationToken).ConfigureAwait(false);
                total += src.Length;
            }
        }

        return total;
    }

    private static ZestPersistenceProvider ResolveProvider(
        ZestBackupOptions options,
        IConfiguration? configuration)
    {
        if (options.Provider is { } explicitProvider)
            return explicitProvider;

        var persistence = configuration?.GetSection(ZestPersistenceOptions.SectionName)
            .Get<ZestPersistenceOptions>();
        return persistence?.Provider ?? ZestPersistenceProvider.Sqlite;
    }

    private static string ResolveConnectionString(ZestBackupOptions options, IConfiguration? configuration)
    {
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
            return options.ConnectionString.Trim();

        var fromConfig = configuration?.GetConnectionString(
            ZestPersistenceServiceCollectionExtensions.DefaultConnectionName);
        if (!string.IsNullOrWhiteSpace(fromConfig))
            return fromConfig.Trim();

        return ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection;
    }

    private static PageExportDto ToPageDto(DynamicPage page) => new()
    {
        Id = page.Id,
        Title = page.Title,
        Slug = page.Slug,
        Status = page.Status.ToString(),
        DraftJson = PersistenceJson.SerializeCanvas(page.Draft),
        LiveJson = page.Live is null ? null : PersistenceJson.SerializeCanvas(page.Live),
        CreatedAtUtc = page.CreatedAtUtc,
        UpdatedAtUtc = page.UpdatedAtUtc,
        PublishedAtUtc = page.PublishedAtUtc,
        LatestRevisionNumber = page.LatestRevisionNumber,
        Revisions = page.Revisions.Select(r => new PageRevisionExportDto
        {
            Id = r.Id,
            Number = r.Number,
            Title = r.Title,
            Slug = r.Slug,
            SnapshotJson = PersistenceJson.SerializeCanvas(r.Snapshot),
            CreatedAtUtc = r.CreatedAtUtc,
            Note = r.Note
        }).ToList()
    };

    private static MediaExportDto ToMediaDto(MediaAsset asset) => new()
    {
        Id = asset.Id,
        FileName = asset.FileName,
        ContentType = asset.ContentType,
        SizeBytes = asset.SizeBytes,
        BlobPath = asset.BlobPath,
        Title = asset.Title,
        AltText = asset.AltText,
        CreatedAtUtc = asset.CreatedAtUtc,
        UpdatedAtUtc = asset.UpdatedAtUtc
    };

    private static FormExportDto ToFormDto(FormDefinition form) => new()
    {
        Id = form.Id,
        Name = form.Name,
        Slug = form.Slug,
        Description = form.Description,
        IsPublished = form.IsPublished,
        CreatedAtUtc = form.CreatedAtUtc,
        UpdatedAtUtc = form.UpdatedAtUtc,
        FieldsJson = PersistenceJson.SerializeFormSchema(form.Fields, form.Steps)
    };

    private static FormSubmissionExportDto ToSubmissionDto(FormSubmission submission) => new()
    {
        Id = submission.Id,
        FormId = submission.FormId,
        FormSlug = submission.FormSlug,
        ValuesJson = PersistenceJson.SerializeValues(submission.Values),
        SubmittedAtUtc = submission.SubmittedAtUtc
    };

    private static ContentTypeExportDto ToContentTypeDto(ContentTypeDefinition type) => new()
    {
        Id = type.Id,
        Alias = type.Alias,
        Name = type.Name,
        Description = type.Description,
        UsesCanvas = type.UsesCanvas,
        IsSystem = type.IsSystem,
        CreatedAtUtc = type.CreatedAtUtc,
        UpdatedAtUtc = type.UpdatedAtUtc,
        CatalogJson = PersistenceJson.SerializeContentTypeCatalog(type.Fields)
    };

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
        catch (IOException)
        {
            // best-effort
        }
        catch (UnauthorizedAccessException)
        {
            // best-effort
        }
    }

    private sealed class ContentExportDto
    {
        public DateTimeOffset ExportedAtUtc { get; set; }
        public List<PageExportDto> Pages { get; set; } = [];
        public List<MediaExportDto> Media { get; set; } = [];
        public List<FormExportDto> Forms { get; set; } = [];
        public List<FormSubmissionExportDto> FormSubmissions { get; set; } = [];
        public List<ContentTypeExportDto> ContentTypes { get; set; } = [];
    }

    private sealed class PageExportDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string DraftJson { get; set; } = "{}";
        public string? LiveJson { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset UpdatedAtUtc { get; set; }
        public DateTimeOffset? PublishedAtUtc { get; set; }
        public int LatestRevisionNumber { get; set; }
        public List<PageRevisionExportDto> Revisions { get; set; } = [];
    }

    private sealed class PageRevisionExportDto
    {
        public Guid Id { get; set; }
        public int Number { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string SnapshotJson { get; set; } = "{}";
        public DateTimeOffset CreatedAtUtc { get; set; }
        public string? Note { get; set; }
    }

    private sealed class MediaExportDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public string BlobPath { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? AltText { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset UpdatedAtUtc { get; set; }
    }

    private sealed class FormExportDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsPublished { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset UpdatedAtUtc { get; set; }
        public string FieldsJson { get; set; } = "[]";
    }

    private sealed class FormSubmissionExportDto
    {
        public Guid Id { get; set; }
        public Guid FormId { get; set; }
        public string FormSlug { get; set; } = string.Empty;
        public string ValuesJson { get; set; } = "{}";
        public DateTimeOffset SubmittedAtUtc { get; set; }
    }

    private sealed class ContentTypeExportDto
    {
        public Guid Id { get; set; }
        public string Alias { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool UsesCanvas { get; set; }
        public bool IsSystem { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset UpdatedAtUtc { get; set; }
        public string CatalogJson { get; set; } = "[]";
    }
}
