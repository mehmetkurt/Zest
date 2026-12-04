namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation sözleşmesi (<c>Zest:Installation</c>).
/// Marker config değil — Provider/CS hâlâ <c>Zest:Persistence</c> / <c>ConnectionStrings</c>
/// (+ overlay <c>appsettings.Installation.json</c>).
/// </summary>
public sealed class ZestInstallationOptions
{
    public const string SectionName = "Zest:Installation";

    /// <summary>Varsayılan overlay dosya adı (DataDir altında).</summary>
    public const string DefaultOverlayFileName = "appsettings.Installation.json";

    /// <summary>Varsayılan paylaşılan data dir (Admin+Public; ContentRoot’a göreli).</summary>
    public const string DefaultDataDir = "../../zest-data";

    /// <summary>
    /// Akış modu. Varsayılan <see cref="ZestInstallationMode.Interactive"/>.
    /// </summary>
    public ZestInstallationMode Mode { get; set; } = ZestInstallationMode.Interactive;

    /// <summary>
    /// Paylaşılan data dizini (D6) — overlay + marker kökü. Göreli → ContentRoot.
    /// Varsayılan <see cref="DefaultDataDir"/>.
    /// </summary>
    public string DataDir { get; set; } = DefaultDataDir;

    /// <summary>
    /// Disk marker dosya adı veya mutlak yol. Göreli → <see cref="DataDir"/>.
    /// Varsayılan <c>zest-installation.json</c>.
    /// </summary>
    public string StatePath { get; set; } = "zest-installation.json";

    /// <summary>
    /// Overlay dosya adı veya mutlak yol. Göreli → <see cref="DataDir"/>.
    /// </summary>
    public string OverlayFileName { get; set; } = DefaultOverlayFileName;

    /// <summary>
    /// <c>true</c> → tamamlanmış kurulumda seçimleri yeniden aç (tehlikeli; varsayılan <c>false</c>).
    /// </summary>
    public bool AllowReconfigure { get; set; }

    /// <summary>
    /// Opsiyonel first-run bootstrap secret. GET teşhiste değeri dönülmez.
    /// POST <c>X-Zest-Setup-Secret</c> ile <c>zest.settings</c> yerine geçer.
    /// </summary>
    public string? SetupSecret { get; set; }
}
