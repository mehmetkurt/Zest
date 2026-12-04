namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation config export (teşhis) — secret’lar maskeli.
/// </summary>
public sealed class ZestInstallationExportDocument
{
    public int Version { get; init; } = 1;

    public required string ExportedUtc { get; init; }

    public required string Mode { get; init; }

    public required bool Installed { get; init; }

    public required bool AllowReconfigure { get; init; }

    public required bool PendingRestart { get; init; }

    public string? Source { get; init; }

    public required string StatePath { get; init; }

    public required string OverlayPath { get; init; }

    public required string PersistenceProvider { get; init; }

    public required string AuthMode { get; init; }

    public required string IdentityStore { get; init; }

    /// <summary>Maskelenmiş CMS CS (overlay veya aktif).</summary>
    public string? ConnectionStringMasked { get; init; }

    /// <summary>Maskelenmiş Identity CS.</summary>
    public string? IdentityConnectionStringMasked { get; init; }

    public bool HasSetupSecret { get; init; }

    public string? RecipeApplied { get; init; }

    public string? PendingRecipe { get; init; }

    /// <summary>Overlay JSON (maskelenmiş); dosya yoksa null.</summary>
    public object? OverlayMasked { get; init; }

    public object? Marker { get; init; }

    /// <summary>Sabit operatör uyarısı — migration tooling yok.</summary>
    public string DataMigrationNote { get; init; } =
        "Provider değişiminde otomatik Sqlite→Postgres/Mongo taşıma yok; yeni kurulum varsayımı.";
}
