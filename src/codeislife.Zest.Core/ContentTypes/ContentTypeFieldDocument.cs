namespace codeislife.Zest.Core.ContentTypes;

/// <summary>ContentType katalog alan DTO’su.</summary>
public sealed class ContentTypeFieldDocument
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public ContentTypeFieldKind FieldKind { get; init; }
    public bool Required { get; init; }
    public int SortOrder { get; init; }
}
