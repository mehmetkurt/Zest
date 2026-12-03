using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Domain.ContentTypes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>EF kalıcı katalog store — product/category/project CRUD.</summary>
public sealed class CatalogStore(ICatalogEntryRepository repository) : ICatalogStore
{
    public async Task<IReadOnlyList<CatalogEntryDocument>> ListAsync(
        string? contentTypeAlias = null,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default)
    {
        var items = await repository
            .ListAsync(contentTypeAlias, publishedOnly, cancellationToken)
            .ConfigureAwait(false);
        return items.Select(ToDocument).ToList();
    }

    public async Task<CatalogEntryDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return item is null ? null : ToDocument(item);
    }

    public async Task<CatalogEntryDocument?> GetBySlugAsync(
        string contentTypeAlias,
        string slug,
        bool publishedOnly = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        var item = await repository
            .GetBySlugAsync(contentTypeAlias, slug, cancellationToken)
            .ConfigureAwait(false);
        if (item is null)
            return null;
        if (publishedOnly && !item.IsPublished)
            return null;
        return ToDocument(item);
    }

    public async Task<CatalogEntryDocument> CreateAsync(
        CatalogEntryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.ContentTypeAlias);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Title);

        var entry = CatalogEntry.Create(
            contentTypeAlias: input.ContentTypeAlias,
            title: input.Title,
            slug: input.Slug,
            publish: input.Publish == true,
            values: input.Values);

        await repository.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        return ToDocument(entry);
    }

    public async Task<CatalogEntryDocument?> UpdateAsync(
        Guid id,
        CatalogEntryInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Title);

        var entry = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (entry is null)
            return null;

        entry.Update(
            title: input.Title,
            slug: input.Slug,
            publish: input.Publish,
            values: input.Values);

        await repository.UpdateAsync(entry, cancellationToken).ConfigureAwait(false);
        return ToDocument(entry);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (existing is null)
            return false;

        await repository.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private static CatalogEntryDocument ToDocument(CatalogEntry entry) => new()
    {
        Id = entry.Id,
        ContentTypeAlias = entry.ContentTypeAlias,
        Title = entry.Title,
        Slug = entry.Slug,
        IsPublished = entry.IsPublished,
        Values = new Dictionary<string, string>(entry.Values, StringComparer.OrdinalIgnoreCase),
        CreatedAtUtc = entry.CreatedAtUtc,
        UpdatedAtUtc = entry.UpdatedAtUtc
    };
}
