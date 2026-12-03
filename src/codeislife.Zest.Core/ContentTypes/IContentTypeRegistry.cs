namespace codeislife.Zest.Core.ContentTypes;

/// <summary>
/// ContentType registry — canvas yanında tip tanımla/kaydet/listele (EF + JSON katalog).
/// Full CPT / marketplace / Umbraco document type değil.
/// </summary>
public interface IContentTypeRegistry
{
    Task<IReadOnlyList<ContentTypeDocument>> ListAsync(CancellationToken cancellationToken = default);

    Task<ContentTypeDocument?> GetByAliasAsync(string alias, CancellationToken cancellationToken = default);

    Task<ContentTypeDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Yeni tip kaydı (alias benzersiz).</summary>
    Task<ContentTypeDocument> RegisterAsync(
        string alias,
        string name,
        string? description = null,
        bool usesCanvas = false,
        IReadOnlyList<ContentTypeFieldInput>? fields = null,
        CancellationToken cancellationToken = default);
}
