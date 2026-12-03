namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Public chrome nav öğesi — <c>chrome.headerNav</c> / <c>chrome.footerNav</c>.
/// Tema-agnostik; müşteri markası/kategori adları config’te (hardcode değil).
/// </summary>
public sealed class ZestChromeNavItem
{
    public required string Label { get; init; }

    public required string Href { get; init; }

    /// <summary>Kapalı öğeler chrome’da basılmaz (Y/N IA kilidi).</summary>
    public bool Enabled { get; init; } = true;
}
