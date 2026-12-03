namespace codeislife.Zest.Core.Themes;

/// <summary>Aktif tema yapılandırması — marketplace yok.</summary>
public sealed class ZestThemeOptions
{
    public const string SectionName = "Zest:Themes";

    /// <summary>Başlangıç aktif tema id (kayıtlı olmalı). Boşsa Default.</summary>
    public string? ActiveThemeId { get; set; }
}
