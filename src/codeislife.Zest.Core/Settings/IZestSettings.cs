using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Global <c>zest.settings.json</c> — widget varsayılanları (DefaultItems / CTA / form alanları).
/// Temada iş mantığı yok; yalnız veri. Override: gömülü Core → (ileride host dosyası).
/// </summary>
public interface IZestSettings
{
    /// <summary>Ayar belgesi sürümü.</summary>
    string Version { get; }

    /// <summary>Widget tipi için defaults nesnesi; yoksa <c>null</c>.</summary>
    JsonElement? GetWidgetDefaults(string widgetType);

    /// <summary>Widget defaults içinden string alan.</summary>
    string? GetWidgetString(string widgetType, string propertyName);

    /// <summary>Widget defaults içinden dizi alan (tiles / counters / items / fields).</summary>
    IReadOnlyList<JsonElement> GetWidgetArray(string widgetType, string propertyName);
}
