namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Dinamik paket keşfi — output + <c>plugins/</c> klasör taraması (process restart; hot-swap OUT).
/// </summary>
public sealed class ZestPackageDiscoveryOptions
{
    public const string SectionName = "Zest:Packages";

    /// <summary>
    /// ContentRoot / BaseDirectory göreli veya mutlak plugin kökleri.
    /// </summary>
    public string[] PluginDirectories { get; set; } = ["plugins"];

    /// <summary>
    /// <see cref="AppContext.BaseDirectory"/> altında convention DLL tara.
    /// </summary>
    public bool IncludeBaseDirectory { get; set; } = true;

    public string ModuleNamePrefix { get; set; } = "codeislife.Zest.Modules.";

    public string WidgetNamePrefix { get; set; } = "codeislife.Zest.Widget.";

    public string ThemeNamePrefix { get; set; } = "codeislife.Zest.Theme.";
}
