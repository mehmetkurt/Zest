using codeislife.Zest.Core.ContentTypes;

namespace codeislife.Zest.Modules.Contents.Admin.Models;

/// <summary>Schema-driven katalog liste/detay (Phase 8 madde 6; full CPT UI değil).</summary>
public sealed class CatalogAdminListModel
{
    public required ContentTypeDocument ContentType { get; init; }
    public required IReadOnlyList<CatalogEntryDocument> Items { get; init; }
}

public sealed class CatalogAdminDetailModel
{
    public required ContentTypeDocument ContentType { get; init; }
    public required CatalogEntryDocument Entry { get; init; }
}
