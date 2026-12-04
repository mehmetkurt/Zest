namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation sözleşmesi (<c>Zest:Installation</c>).
/// Marker config değil — Provider/CS hâlâ <c>Zest:Persistence</c> / <c>ConnectionStrings</c>.
/// Wizard yazma / gate / restart sonraki fazlar (OUT bu faz).
/// </summary>
public sealed class ZestInstallationOptions
{
    public const string SectionName = "Zest:Installation";

    /// <summary>
    /// Akış modu. Varsayılan <see cref="ZestInstallationMode.Interactive"/>.
    /// </summary>
    public ZestInstallationMode Mode { get; set; } = ZestInstallationMode.Interactive;

    /// <summary>
    /// Disk marker dosya yolu (göreli → ContentRoot). Varsayılan <c>zest-installation.json</c>.
    /// </summary>
    public string StatePath { get; set; } = "zest-installation.json";

    /// <summary>
    /// <c>true</c> → tamamlanmış kurulumda seçimleri yeniden aç (tehlikeli; varsayılan <c>false</c>).
    /// </summary>
    public bool AllowReconfigure { get; set; }

    /// <summary>
    /// Opsiyonel first-run bootstrap secret (Faz 3). GET teşhiste değeri dönülmez.
    /// </summary>
    public string? SetupSecret { get; set; }
}
