namespace codeislife.Zest.Core.ContentTypes;

/// <summary>Katalog kayıt oluşturma / güncelleme girdisi.</summary>
public sealed class CatalogEntryInput
{
    public required string ContentTypeAlias { get; init; }
    public required string Title { get; init; }
    public string? Slug { get; init; }
    /// <summary>null = yayın durumunu değiştirme (update); create’te false varsayılır.</summary>
    public bool? Publish { get; init; }
    public IReadOnlyDictionary<string, string?>? Values { get; init; }
}
