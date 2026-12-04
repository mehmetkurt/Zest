using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Persistence.Entities;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using MongoDB.Driver;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Infrastructure.Persistence.Mongo;

public sealed class MongoDynamicPageRepository(ZestMongoContext mongo) : IDynamicPageRepository
{
    public async Task<DynamicPage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.Pages.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<DynamicPage?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var normalized = slug.Trim().ToLowerInvariant().Replace(' ', '-');
        var record = await mongo.Pages.Find(x => x.Slug == normalized).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<DynamicPage>> ListAsync(CancellationToken cancellationToken = default)
    {
        var records = await mongo.Pages.Find(FilterDefinition<DynamicPageRecord>.Empty)
            .SortBy(x => x.Title)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public async Task AddAsync(DynamicPage page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        if (await mongo.Pages.Find(x => x.Id == page.Id).AnyAsync(cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Page '{page.Id}' already exists.");
        if (await mongo.Pages.Find(x => x.Slug == page.Slug).AnyAsync(cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Page slug '{page.Slug}' already exists.");

        await mongo.Pages.InsertOneAsync(PersistenceMapper.ToRecord(page), cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task UpdateAsync(DynamicPage page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        var existing = await mongo.Pages.Find(x => x.Id == page.Id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Page '{page.Id}' was not found.");

        if (await mongo.Pages.Find(x => x.Slug == page.Slug && x.Id != page.Id).AnyAsync(cancellationToken)
                .ConfigureAwait(false))
            throw new InvalidOperationException($"Page slug '{page.Slug}' already exists.");

        PersistenceMapper.CopyToRecord(page, existing);
        await mongo.Pages.ReplaceOneAsync(x => x.Id == page.Id, existing, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}

public sealed class MongoMediaAssetRepository(ZestMongoContext mongo) : IMediaAssetRepository
{
    public async Task<MediaAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.MediaAssets.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<MediaAsset>> ListAsync(CancellationToken cancellationToken = default)
    {
        var records = await mongo.MediaAssets.Find(FilterDefinition<MediaAssetRecord>.Empty)
            .SortByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public Task AddAsync(MediaAsset asset, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return mongo.MediaAssets.InsertOneAsync(PersistenceMapper.ToRecord(asset), cancellationToken: cancellationToken);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => mongo.MediaAssets.DeleteOneAsync(x => x.Id == id, cancellationToken);
}

public sealed class MongoFormDefinitionRepository(ZestMongoContext mongo) : IFormDefinitionRepository
{
    public async Task<FormDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.FormDefinitions.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<FormDefinition?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var normalized = slug.Trim().ToLowerInvariant();
        var record = await mongo.FormDefinitions.Find(x => x.Slug == normalized)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<FormDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        var records = await mongo.FormDefinitions.Find(FilterDefinition<FormDefinitionRecord>.Empty)
            .SortBy(x => x.Name)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public async Task AddAsync(FormDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        await mongo.FormDefinitions.InsertOneAsync(
            PersistenceMapper.ToRecord(definition),
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateAsync(FormDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var existing = await mongo.FormDefinitions.Find(x => x.Id == definition.Id)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Form '{definition.Id}' was not found.");
        PersistenceMapper.CopyToRecord(definition, existing);
        await mongo.FormDefinitions.ReplaceOneAsync(
            x => x.Id == definition.Id,
            existing,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => mongo.FormDefinitions.DeleteOneAsync(x => x.Id == id, cancellationToken);
}

public sealed class MongoFormSubmissionRepository(ZestMongoContext mongo) : IFormSubmissionRepository
{
    public async Task<FormSubmission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.FormSubmissions.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<FormSubmission>> ListByFormIdAsync(
        Guid formId,
        CancellationToken cancellationToken = default)
    {
        var records = await mongo.FormSubmissions.Find(x => x.FormId == formId)
            .SortByDescending(x => x.SubmittedAtUtc)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public Task AddAsync(FormSubmission submission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(submission);
        return mongo.FormSubmissions.InsertOneAsync(
            PersistenceMapper.ToRecord(submission),
            cancellationToken: cancellationToken);
    }

    public Task DeleteByFormIdAsync(Guid formId, CancellationToken cancellationToken = default)
        => mongo.FormSubmissions.DeleteManyAsync(x => x.FormId == formId, cancellationToken);
}

public sealed class MongoContentTypeRepository(ZestMongoContext mongo) : IContentTypeRepository
{
    public async Task<ContentTypeDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.ContentTypes.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<ContentTypeDefinition?> GetByAliasAsync(string alias, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        var normalized = alias.Trim().ToLowerInvariant();
        var record = await mongo.ContentTypes.Find(x => x.Alias == normalized)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<ContentTypeDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        var records = await mongo.ContentTypes.Find(FilterDefinition<ContentTypeRecord>.Empty)
            .SortBy(x => x.Alias)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public Task AddAsync(ContentTypeDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return mongo.ContentTypes.InsertOneAsync(
            PersistenceMapper.ToRecord(definition),
            cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(ContentTypeDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var existing = await mongo.ContentTypes.Find(x => x.Id == definition.Id)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Content type '{definition.Id}' was not found.");
        PersistenceMapper.CopyToRecord(definition, existing);
        await mongo.ContentTypes.ReplaceOneAsync(
            x => x.Id == definition.Id,
            existing,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => mongo.ContentTypes.DeleteOneAsync(x => x.Id == id, cancellationToken);
}

public sealed class MongoCatalogEntryRepository(ZestMongoContext mongo) : ICatalogEntryRepository
{
    public async Task<CatalogEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.CatalogEntries.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<CatalogEntry?> GetBySlugAsync(
        string contentTypeAlias,
        string slug,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var alias = contentTypeAlias.Trim().ToLowerInvariant();
        var normalized = slug.Trim().ToLowerInvariant().Replace(' ', '-');
        var record = await mongo.CatalogEntries
            .Find(x => x.ContentTypeAlias == alias && x.Slug == normalized)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<CatalogEntry>> ListAsync(
        string? contentTypeAlias = null,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default)
    {
        var filter = FilterDefinition<CatalogEntryRecord>.Empty;
        if (!string.IsNullOrWhiteSpace(contentTypeAlias))
        {
            var alias = contentTypeAlias.Trim().ToLowerInvariant();
            filter &= Builders<CatalogEntryRecord>.Filter.Eq(x => x.ContentTypeAlias, alias);
        }

        if (publishedOnly)
            filter &= Builders<CatalogEntryRecord>.Filter.Eq(x => x.IsPublished, true);

        var records = await mongo.CatalogEntries.Find(filter)
            .SortBy(x => x.Title)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public Task AddAsync(CatalogEntry entry, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return mongo.CatalogEntries.InsertOneAsync(
            PersistenceMapper.ToRecord(entry),
            cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(CatalogEntry entry, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var existing = await mongo.CatalogEntries.Find(x => x.Id == entry.Id)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Catalog entry '{entry.Id}' was not found.");
        PersistenceMapper.CopyToRecord(entry, existing);
        await mongo.CatalogEntries.ReplaceOneAsync(
            x => x.Id == entry.Id,
            existing,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => mongo.CatalogEntries.DeleteOneAsync(x => x.Id == id, cancellationToken);
}

public sealed class MongoPaneAssignmentRepository(ZestMongoContext mongo) : IPaneAssignmentRepository
{
    public async Task<PaneAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await mongo.PaneAssignments.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<PaneAssignment>> ListAsync(CancellationToken cancellationToken = default)
    {
        var records = await mongo.PaneAssignments.Find(FilterDefinition<PaneAssignmentRecord>.Empty)
            .SortBy(x => x.SortOrder)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public async Task<IReadOnlyList<PaneAssignment>> ListByZoneAsync(
        string zoneId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneId);
        var zone = zoneId.Trim();
        var records = await mongo.PaneAssignments.Find(x => x.ZoneId == zone)
            .SortBy(x => x.SortOrder)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(PersistenceMapper.ToDomain).ToList();
    }

    public Task AddAsync(PaneAssignment assignment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        return mongo.PaneAssignments.InsertOneAsync(
            PersistenceMapper.ToRecord(assignment),
            cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(PaneAssignment assignment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        var existing = await mongo.PaneAssignments.Find(x => x.Id == assignment.Id)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Pane assignment '{assignment.Id}' was not found.");
        PersistenceMapper.CopyToRecord(assignment, existing);
        await mongo.PaneAssignments.ReplaceOneAsync(
            x => x.Id == assignment.Id,
            existing,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => mongo.PaneAssignments.DeleteOneAsync(x => x.Id == id, cancellationToken);
}

public sealed class MongoActiveThemeStore(ZestMongoContext mongo) : IActiveThemeStore
{
    public const int SingletonId = 1;

    public string? GetActiveThemeId()
    {
        var record = mongo.ActiveThemes.Find(x => x.Id == SingletonId).FirstOrDefault();
        return string.IsNullOrWhiteSpace(record?.ThemeId) ? null : record.ThemeId.Trim();
    }

    public void SetActiveThemeId(string themeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(themeId);
        var normalized = themeId.Trim();
        var record = new ActiveThemeRecord
        {
            Id = SingletonId,
            ThemeId = normalized,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        mongo.ActiveThemes.ReplaceOne(
            x => x.Id == SingletonId,
            record,
            new ReplaceOptions { IsUpsert = true });
    }
}

public sealed class MongoZestSiteSettingsStore(ZestMongoContext mongo) : IZestSiteSettingsStore
{
    public const int SingletonId = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ZestSiteSettingsOverlay? GetOverlay()
    {
        var record = mongo.SiteSettings.Find(x => x.Id == SingletonId).FirstOrDefault();
        if (record is null || string.IsNullOrWhiteSpace(record.DocumentJson))
            return null;
        return JsonSerializer.Deserialize<ZestSiteSettingsOverlay>(record.DocumentJson, JsonOptions);
    }

    public void SaveOverlay(ZestSiteSettingsOverlay overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        var record = new SiteSettingsRecord
        {
            Id = SingletonId,
            DocumentJson = JsonSerializer.Serialize(overlay, JsonOptions),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        mongo.SiteSettings.ReplaceOne(
            x => x.Id == SingletonId,
            record,
            new ReplaceOptions { IsUpsert = true });
    }
}

public sealed class MongoZestFormsNotifySettingsStore(ZestMongoContext mongo) : IZestFormsNotifySettingsStore
{
    public const int SingletonId = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ZestFormsNotifyOptions? GetOverlay()
    {
        var record = mongo.FormsNotifySettings.Find(x => x.Id == SingletonId).FirstOrDefault();
        if (record is null || string.IsNullOrWhiteSpace(record.DocumentJson))
            return null;
        return JsonSerializer.Deserialize<ZestFormsNotifyOptions>(record.DocumentJson, JsonOptions);
    }

    public void SaveOverlay(ZestFormsNotifyOptions overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        var record = new FormsNotifySettingsRecord
        {
            Id = SingletonId,
            DocumentJson = JsonSerializer.Serialize(overlay, JsonOptions),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        mongo.FormsNotifySettings.ReplaceOne(
            x => x.Id == SingletonId,
            record,
            new ReplaceOptions { IsUpsert = true });
    }
}

public sealed class MongoMigrationLedger(ZestMongoContext mongo) : IMigrationLedger
{
    public async Task<IReadOnlyList<MigrationLedgerEntry>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await mongo.MigrationLedger.Find(FilterDefinition<MigrationLedgerRecord>.Empty)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return rows
            .OrderBy(e => e.AppliedAtUtc)
            .ThenBy(e => e.Id, StringComparer.OrdinalIgnoreCase)
            .Select(e => new MigrationLedgerEntry(e.Id, e.Version, e.AppliedAtUtc))
            .ToList();
    }

    public Task<bool> HasAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return mongo.MigrationLedger.Find(x => x.Id == id).AnyAsync(cancellationToken);
    }

    public async Task RecordAsync(string id, string version, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        if (await mongo.MigrationLedger.Find(x => x.Id == id).AnyAsync(cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Migration already recorded: {id}");

        await mongo.MigrationLedger.InsertOneAsync(
            new MigrationLedgerRecord
            {
                Id = id.Trim(),
                Version = version.Trim(),
                AppliedAtUtc = DateTimeOffset.UtcNow
            },
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public Task RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return mongo.MigrationLedger.DeleteOneAsync(x => x.Id == id, cancellationToken);
    }
}
