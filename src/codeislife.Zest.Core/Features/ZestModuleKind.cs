namespace codeislife.Zest.Core.Features;

/// <summary>
/// <c>zest.module.json</c> <c>kind</c> — amaca uygun Feature alt tipi.
/// Theme Feature değildir (<see cref="Themes.IZestTheme"/>).
/// </summary>
public enum ZestModuleKind
{
    /// <summary>Genel Feature (içerik, medya, form, …).</summary>
    Base = 0,

    /// <summary>Ödeme sağlayıcı / checkout kancası.</summary>
    Payment = 1,

    /// <summary>Feature + widget strategy contribution.</summary>
    Widget = 2
}

/// <summary>Manifest string ↔ <see cref="ZestModuleKind"/>.</summary>
public static class ZestModuleKinds
{
    public const string Base = "base";
    public const string Payment = "payment";
    public const string Widget = "widget";

    public static ZestModuleKind Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ZestModuleKind.Base;

        return value.Trim().ToLowerInvariant() switch
        {
            Payment => ZestModuleKind.Payment,
            Widget => ZestModuleKind.Widget,
            Base => ZestModuleKind.Base,
            _ => ZestModuleKind.Base
        };
    }

    public static string ToManifestValue(ZestModuleKind kind) =>
        kind switch
        {
            ZestModuleKind.Payment => Payment,
            ZestModuleKind.Widget => Widget,
            _ => Base
        };
}
