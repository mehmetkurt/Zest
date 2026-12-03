namespace codeislife.Zest.Core.ContentTypes;

/// <summary>ContentType kayıt / güncelleme alan girdisi.</summary>
public sealed class ContentTypeFieldInput
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public ContentTypeFieldKind FieldKind { get; set; } = ContentTypeFieldKind.Text;
    public bool Required { get; set; }
    public int SortOrder { get; set; }
}
