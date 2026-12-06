namespace codeislife.Zest.Core.Features;

/// <summary>
/// Feature yaşam döngüsü durumu (host tarafından izlenir).
/// CP5: Drain / Retired — process Blue-Green kapanış hizası (in-process hot-swap OUT).
/// </summary>
public enum ZestFeatureState
{
    Discovered = 0,
    Installed = 1,
    Activated = 2,
    Deactivated = 3,
    /// <summary>Yeni iş kabul edilmiyor; devam eden istekler bitene kadar beklenir.</summary>
    Draining = 4,
    /// <summary>Bu process için paket kalıcı olarak devre dışı (shutdown sonrası).</summary>
    Retired = 5
}
