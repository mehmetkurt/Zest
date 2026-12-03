namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Sticky / floating iletişim chrome — <c>chrome.floatingContact</c>.
/// Tema-agnostik veri; skin sınıfları child theme’de. Pane assignment zone’u override eder.
/// </summary>
public sealed class ZestFloatingContactSettings
{
    public bool Enabled { get; init; } = true;

    public string AriaLabel { get; init; } = "Hızlı iletişim";

    public ZestFloatingContactSlot Tel { get; init; } = new();

    public ZestFloatingContactSlot WhatsApp { get; init; } = new();

    public ZestFloatingContactSlot Mailto { get; init; } = new() { Enabled = false };
}

/// <summary>Floating contact slot (tel / WhatsApp / mailto).</summary>
public sealed class ZestFloatingContactSlot
{
    public bool Enabled { get; init; } = true;

    public string Href { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;

    public string AriaLabel { get; init; } = string.Empty;
}
