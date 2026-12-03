using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>Varsayılan boş tema — Header / Content / Footer zone'ları.</summary>
public sealed class DefaultZestTheme : IZestTheme
{
    public ZestThemeManifest Manifest { get; } = new()
    {
        Id = "Zest.Theme.Default",
        Name = "Default",
        Version = "0.1.0",
        Zones = ["Header", "Content", "Footer"]
    };
}
