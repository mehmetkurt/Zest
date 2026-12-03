using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Persistence.Entities;
using codeislife.Zest.Infrastructure.Persistence.Json;

namespace codeislife.Zest.Infrastructure.Persistence.Mapping;

internal static class PersistenceMapper
{
    public static DynamicPage ToDomain(DynamicPageRecord record)
    {
        if (!Enum.TryParse<PagePublicationStatus>(record.Status, ignoreCase: true, out var status))
            status = PagePublicationStatus.Draft;

        var revisions = record.Revisions
            .OrderBy(r => r.Number)
            .Select(ToDomain)
            .ToList();

        return DynamicPage.Rehydrate(
            id: record.Id,
            title: record.Title,
            slug: record.Slug,
            status: status,
            draft: PersistenceJson.DeserializeCanvas(record.DraftJson),
            live: record.LiveJson is null ? null : PersistenceJson.DeserializeCanvas(record.LiveJson),
            createdAtUtc: record.CreatedAtUtc,
            updatedAtUtc: record.UpdatedAtUtc,
            publishedAtUtc: record.PublishedAtUtc,
            latestRevisionNumber: record.LatestRevisionNumber,
            draftDirtySincePublish: record.DraftDirtySincePublish,
            revisions: revisions);
    }

    public static PageRevision ToDomain(PageRevisionRecord record) => new()
    {
        Id = record.Id,
        PageId = record.PageId,
        Number = record.Number,
        Title = record.Title,
        Slug = record.Slug,
        Snapshot = PersistenceJson.DeserializeCanvas(record.SnapshotJson),
        CreatedAtUtc = record.CreatedAtUtc,
        Note = record.Note
    };

    public static DynamicPageRecord ToRecord(DynamicPage page)
    {
        var record = new DynamicPageRecord();
        CopyToRecord(page, record);
        return record;
    }

    public static void CopyToRecord(DynamicPage page, DynamicPageRecord record)
    {
        record.Id = page.Id;
        record.Title = page.Title;
        record.Slug = page.Slug;
        record.Status = page.Status.ToString();
        record.DraftJson = PersistenceJson.SerializeCanvas(page.Draft);
        record.LiveJson = page.Live is null ? null : PersistenceJson.SerializeCanvas(page.Live);
        record.CreatedAtUtc = page.CreatedAtUtc;
        record.UpdatedAtUtc = page.UpdatedAtUtc;
        record.PublishedAtUtc = page.PublishedAtUtc;
        record.LatestRevisionNumber = page.LatestRevisionNumber;
        // Published iken HasUnpublishedChanges ≈ domain _draftDirtySincePublish
        record.DraftDirtySincePublish =
            page.Status == PagePublicationStatus.Published && page.HasUnpublishedChanges;
        SyncRevisions(page, record);
    }

    private static void SyncRevisions(DynamicPage page, DynamicPageRecord record)
    {
        var existing = record.Revisions.ToDictionary(r => r.Id);
        var keep = new HashSet<Guid>();

        foreach (var revision in page.Revisions)
        {
            keep.Add(revision.Id);
            if (!existing.TryGetValue(revision.Id, out var row))
            {
                row = new PageRevisionRecord { Id = revision.Id, PageId = page.Id };
                record.Revisions.Add(row);
            }

            row.PageId = page.Id;
            row.Number = revision.Number;
            row.Title = revision.Title;
            row.Slug = revision.Slug;
            row.SnapshotJson = PersistenceJson.SerializeCanvas(revision.Snapshot);
            row.CreatedAtUtc = revision.CreatedAtUtc;
            row.Note = revision.Note;
        }

        record.Revisions.RemoveAll(r => !keep.Contains(r.Id));
    }

    public static MediaAsset ToDomain(MediaAssetRecord record)
        => MediaAsset.Rehydrate(
            record.Id,
            record.FileName,
            record.ContentType,
            record.SizeBytes,
            record.BlobPath,
            record.Title,
            record.AltText,
            record.CreatedAtUtc,
            record.UpdatedAtUtc);

    public static MediaAssetRecord ToRecord(MediaAsset asset) => new()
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

    public static FormDefinition ToDomain(FormDefinitionRecord record)
    {
        var (fields, steps) = PersistenceJson.DeserializeFormSchema(record.FieldsJson);
        return FormDefinition.Rehydrate(
            record.Id,
            record.Name,
            record.Slug,
            record.Description,
            record.IsPublished,
            record.CreatedAtUtc,
            record.UpdatedAtUtc,
            fields,
            steps);
    }

    public static FormDefinitionRecord ToRecord(FormDefinition definition) => new()
    {
        Id = definition.Id,
        Name = definition.Name,
        Slug = definition.Slug,
        Description = definition.Description,
        IsPublished = definition.IsPublished,
        FieldsJson = PersistenceJson.SerializeFormSchema(definition.Fields, definition.Steps),
        CreatedAtUtc = definition.CreatedAtUtc,
        UpdatedAtUtc = definition.UpdatedAtUtc
    };

    public static void CopyToRecord(FormDefinition definition, FormDefinitionRecord record)
    {
        record.Id = definition.Id;
        record.Name = definition.Name;
        record.Slug = definition.Slug;
        record.Description = definition.Description;
        record.IsPublished = definition.IsPublished;
        record.FieldsJson = PersistenceJson.SerializeFormSchema(definition.Fields, definition.Steps);
        record.CreatedAtUtc = definition.CreatedAtUtc;
        record.UpdatedAtUtc = definition.UpdatedAtUtc;
    }

    public static FormSubmission ToDomain(FormSubmissionRecord record)
        => FormSubmission.Create(
            formId: record.FormId,
            formSlug: record.FormSlug,
            values: PersistenceJson.DeserializeValues(record.ValuesJson),
            id: record.Id,
            utcNow: record.SubmittedAtUtc);

    public static FormSubmissionRecord ToRecord(FormSubmission submission) => new()
    {
        Id = submission.Id,
        FormId = submission.FormId,
        FormSlug = submission.FormSlug,
        ValuesJson = PersistenceJson.SerializeValues(submission.Values),
        SubmittedAtUtc = submission.SubmittedAtUtc
    };

    public static ContentTypeDefinition ToDomain(ContentTypeRecord record)
        => ContentTypeDefinition.Rehydrate(
            record.Id,
            record.Alias,
            record.Name,
            record.Description,
            record.UsesCanvas,
            record.IsSystem,
            record.CreatedAtUtc,
            record.UpdatedAtUtc,
            PersistenceJson.DeserializeContentTypeCatalog(record.CatalogJson));

    public static ContentTypeRecord ToRecord(ContentTypeDefinition definition) => new()
    {
        Id = definition.Id,
        Alias = definition.Alias,
        Name = definition.Name,
        Description = definition.Description,
        UsesCanvas = definition.UsesCanvas,
        IsSystem = definition.IsSystem,
        CatalogJson = PersistenceJson.SerializeContentTypeCatalog(definition.Fields),
        CreatedAtUtc = definition.CreatedAtUtc,
        UpdatedAtUtc = definition.UpdatedAtUtc
    };

    public static void CopyToRecord(ContentTypeDefinition definition, ContentTypeRecord record)
    {
        record.Id = definition.Id;
        record.Alias = definition.Alias;
        record.Name = definition.Name;
        record.Description = definition.Description;
        record.UsesCanvas = definition.UsesCanvas;
        record.IsSystem = definition.IsSystem;
        record.CatalogJson = PersistenceJson.SerializeContentTypeCatalog(definition.Fields);
        record.CreatedAtUtc = definition.CreatedAtUtc;
        record.UpdatedAtUtc = definition.UpdatedAtUtc;
    }

    public static CatalogEntry ToDomain(CatalogEntryRecord record)
        => CatalogEntry.Rehydrate(
            record.Id,
            record.ContentTypeAlias,
            record.Title,
            record.Slug,
            record.IsPublished,
            record.CreatedAtUtc,
            record.UpdatedAtUtc,
            PersistenceJson.DeserializeValues(record.ValuesJson));

    public static CatalogEntryRecord ToRecord(CatalogEntry entry) => new()
    {
        Id = entry.Id,
        ContentTypeAlias = entry.ContentTypeAlias,
        Title = entry.Title,
        Slug = entry.Slug,
        IsPublished = entry.IsPublished,
        ValuesJson = PersistenceJson.SerializeValues(entry.Values),
        CreatedAtUtc = entry.CreatedAtUtc,
        UpdatedAtUtc = entry.UpdatedAtUtc
    };

    public static void CopyToRecord(CatalogEntry entry, CatalogEntryRecord record)
    {
        record.Id = entry.Id;
        record.ContentTypeAlias = entry.ContentTypeAlias;
        record.Title = entry.Title;
        record.Slug = entry.Slug;
        record.IsPublished = entry.IsPublished;
        record.ValuesJson = PersistenceJson.SerializeValues(entry.Values);
        record.CreatedAtUtc = entry.CreatedAtUtc;
        record.UpdatedAtUtc = entry.UpdatedAtUtc;
    }

    public static PaneAssignment ToDomain(PaneAssignmentRecord record)
        => PaneAssignment.Rehydrate(
            record.Id,
            record.ZoneId,
            record.WidgetType,
            record.ConfigJson,
            record.SortOrder,
            record.CreatedAtUtc,
            record.UpdatedAtUtc);

    public static PaneAssignmentRecord ToRecord(PaneAssignment assignment) => new()
    {
        Id = assignment.Id,
        ZoneId = assignment.ZoneId,
        WidgetType = assignment.WidgetType,
        ConfigJson = assignment.ConfigJson,
        SortOrder = assignment.SortOrder,
        CreatedAtUtc = assignment.CreatedAtUtc,
        UpdatedAtUtc = assignment.UpdatedAtUtc
    };

    public static void CopyToRecord(PaneAssignment assignment, PaneAssignmentRecord record)
    {
        record.Id = assignment.Id;
        record.ZoneId = assignment.ZoneId;
        record.WidgetType = assignment.WidgetType;
        record.ConfigJson = assignment.ConfigJson;
        record.SortOrder = assignment.SortOrder;
        record.CreatedAtUtc = assignment.CreatedAtUtc;
        record.UpdatedAtUtc = assignment.UpdatedAtUtc;
    }
}
