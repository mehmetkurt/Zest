namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Admin’den yazılan site kimliği / chrome overlay — gömülü <c>zest.settings.json</c> üzerine biner.
/// Widget defaults bu aşamada dokunulmaz.
/// </summary>
public sealed class ZestSiteSettingsOverlay
{
    public string? Brand { get; init; }
    public IReadOnlyList<ZestChromeNavItem>? HeaderNav { get; init; }
    public IReadOnlyList<ZestChromeNavItem>? FooterNav { get; init; }
    public ZestDisclosureBandSettings? DisclosureBand { get; init; }
    public ZestOrganizationSettings? Organization { get; init; }
    public ZestFloatingContactSettings? FloatingContact { get; init; }
}
