using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Domain.ContentTypes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>Core seed DTO → Domain <see cref="ContentTypeDefinition"/>.</summary>
internal static class ContentTypeSeedMapper
{
    public static ContentTypeDefinition ToDefinition(ContentTypeSeedDefinition seed)
    {
        ArgumentNullException.ThrowIfNull(seed);

        var fields = seed.Fields.Select(f => ContentTypeField.Create(
            key: f.Key,
            label: f.Label,
            fieldKind: f.FieldKind,
            required: f.Required,
            sortOrder: f.SortOrder));

        return ContentTypeDefinition.Create(
            alias: seed.Alias,
            name: seed.Name,
            description: seed.Description,
            usesCanvas: seed.UsesCanvas,
            isSystem: seed.IsSystem,
            fields: fields);
    }
}
