namespace codeislife.Zest.Core.ContentTypes;

/// <summary>
/// Feature/recipe content-type seed tanımı — Core sözleşme; Domain/Infrastructure kalıcılık uygular.
/// Full CPT / marketplace değil.
/// </summary>
public sealed class ContentTypeSeedDefinition
{
    public required string Alias { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public bool UsesCanvas { get; init; }

    /// <summary>Sistem tipi — silinemez (Feature-owned katalog tipleri dahil).</summary>
    public bool IsSystem { get; init; } = true;

    public IReadOnlyList<ContentTypeFieldInput> Fields { get; init; } = [];
}
