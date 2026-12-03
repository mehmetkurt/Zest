using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Domain.ContentTypes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>EF kalıcı ContentType registry — define/register + list.</summary>
public sealed class ContentTypeRegistry(IContentTypeRepository repository) : IContentTypeRegistry
{
    public async Task<IReadOnlyList<ContentTypeDocument>> ListAsync(CancellationToken cancellationToken = default)
    {
        var items = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        return items.Select(ToDocument).ToList();
    }

    public async Task<ContentTypeDocument?> GetByAliasAsync(
        string alias,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        var item = await repository.GetByAliasAsync(alias, cancellationToken).ConfigureAwait(false);
        return item is null ? null : ToDocument(item);
    }

    public async Task<ContentTypeDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return item is null ? null : ToDocument(item);
    }

    public async Task<ContentTypeDocument> RegisterAsync(
        string alias,
        string name,
        string? description = null,
        bool usesCanvas = false,
        IReadOnlyList<ContentTypeFieldInput>? fields = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(alias);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var normalizedAlias = ContentTypeDefinition.NormalizeAlias(alias);
        var existing = await repository.GetByAliasAsync(normalizedAlias, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            throw new InvalidOperationException($"Content type alias '{normalizedAlias}' already exists.");

        var definition = ContentTypeDefinition.Create(
            alias: normalizedAlias,
            name: name,
            description: description,
            usesCanvas: usesCanvas,
            isSystem: false,
            fields: (fields ?? []).Select(ToField));

        await repository.AddAsync(definition, cancellationToken).ConfigureAwait(false);
        return ToDocument(definition);
    }

    private static ContentTypeDocument ToDocument(ContentTypeDefinition definition) => new()
    {
        Id = definition.Id,
        Alias = definition.Alias,
        Name = definition.Name,
        Description = definition.Description,
        UsesCanvas = definition.UsesCanvas,
        IsSystem = definition.IsSystem,
        Fields = definition.Fields.Select(f => new ContentTypeFieldDocument
        {
            Key = f.Key,
            Label = f.Label,
            FieldKind = f.FieldKind,
            Required = f.Required,
            SortOrder = f.SortOrder
        }).ToList(),
        CreatedAtUtc = definition.CreatedAtUtc,
        UpdatedAtUtc = definition.UpdatedAtUtc
    };

    private static ContentTypeField ToField(ContentTypeFieldInput input) => ContentTypeField.Create(
        key: input.Key,
        label: input.Label,
        fieldKind: input.FieldKind,
        required: input.Required,
        sortOrder: input.SortOrder);
}
