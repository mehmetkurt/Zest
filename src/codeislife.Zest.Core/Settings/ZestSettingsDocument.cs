using System.Text.Json;

namespace codeislife.Zest.Core.Settings;

/// <summary>Yüklenmiş <c>zest.settings.json</c> belgesi.</summary>
public sealed class ZestSettingsDocument : IZestSettings
{
    private readonly IReadOnlyDictionary<string, JsonElement> _widgets;
    private readonly JsonElement? _chrome;

    public ZestSettingsDocument(
        string version,
        IReadOnlyDictionary<string, JsonElement> widgets,
        JsonElement? chrome = null)
    {
        Version = string.IsNullOrWhiteSpace(version) ? "0.0.0" : version;
        _widgets = widgets ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        _chrome = chrome;
    }

    public string Version { get; }

    public JsonElement? GetWidgetDefaults(string widgetType)
    {
        if (string.IsNullOrWhiteSpace(widgetType))
            return null;
        return _widgets.TryGetValue(widgetType.Trim(), out var el) ? el : null;
    }

    public string? GetWidgetString(string widgetType, string propertyName)
    {
        var defaults = GetWidgetDefaults(widgetType);
        if (defaults is null || defaults.Value.ValueKind != JsonValueKind.Object)
            return null;
        if (!defaults.Value.TryGetProperty(propertyName, out var prop))
            return null;

        return ReadString(prop);
    }

    public IReadOnlyList<JsonElement> GetWidgetArray(string widgetType, string propertyName)
    {
        var defaults = GetWidgetDefaults(widgetType);
        if (defaults is null || defaults.Value.ValueKind != JsonValueKind.Object)
            return Array.Empty<JsonElement>();
        if (!defaults.Value.TryGetProperty(propertyName, out var prop) || prop.ValueKind != JsonValueKind.Array)
            return Array.Empty<JsonElement>();

        var list = new List<JsonElement>();
        foreach (var item in prop.EnumerateArray())
            list.Add(item.Clone());
        return list;
    }

    public string? GetChromeString(string propertyName)
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object)
            return null;
        if (!_chrome.Value.TryGetProperty(propertyName, out var prop))
            return null;
        return ReadString(prop);
    }

    public IReadOnlyList<ZestChromeNavItem> GetHeaderNav(bool includeDisabled = false)
        => ReadChromeNav("headerNav", includeDisabled);

    public IReadOnlyList<ZestChromeNavItem> GetFooterNav(bool includeDisabled = false)
        => ReadChromeNav("footerNav", includeDisabled);

    private IReadOnlyList<ZestChromeNavItem> ReadChromeNav(string propertyName, bool includeDisabled)
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object)
            return Array.Empty<ZestChromeNavItem>();
        if (!_chrome.Value.TryGetProperty(propertyName, out var arr) || arr.ValueKind != JsonValueKind.Array)
            return Array.Empty<ZestChromeNavItem>();

        var list = new List<ZestChromeNavItem>();
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var label = GetObjectString(el, "label");
            var href = GetObjectString(el, "href");
            if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(href))
                continue;
            var enabled = IsTruthy(GetObjectString(el, "enabled"), defaultWhenMissing: true, el, "enabled");
            if (!includeDisabled && !enabled)
                continue;
            list.Add(new ZestChromeNavItem
            {
                Label = label.Trim(),
                Href = href.Trim(),
                Enabled = enabled
            });
        }

        return list;
    }

    public ZestDisclosureBandSettings GetDisclosureBand()
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object
            || !_chrome.Value.TryGetProperty("disclosureBand", out var band)
            || band.ValueKind != JsonValueKind.Object)
        {
            return new ZestDisclosureBandSettings { Enabled = false };
        }

        return new ZestDisclosureBandSettings
        {
            Enabled = IsTruthy(GetObjectString(band, "enabled"), defaultWhenMissing: false, band, "enabled"),
            Text = GetObjectString(band, "text")?.Trim()
                  ?? "Bu sitede teklif formları için kişisel veri işlenir.",
            LinkLabel = GetObjectString(band, "linkLabel")?.Trim() ?? "KVKK aydınlatma",
            LinkHref = GetObjectString(band, "linkHref")?.Trim() ?? "/kvkk"
        };
    }

    public ZestOrganizationSettings GetOrganization()
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object
            || !_chrome.Value.TryGetProperty("organization", out var org)
            || org.ValueKind != JsonValueKind.Object)
        {
            return new ZestOrganizationSettings();
        }

        ZestPostalAddressSettings? address = null;
        if (org.TryGetProperty("address", out var addr) && addr.ValueKind == JsonValueKind.Object)
        {
            address = new ZestPostalAddressSettings
            {
                StreetAddress = GetObjectString(addr, "streetAddress")?.Trim(),
                AddressLocality = GetObjectString(addr, "addressLocality")?.Trim(),
                AddressRegion = GetObjectString(addr, "addressRegion")?.Trim(),
                PostalCode = GetObjectString(addr, "postalCode")?.Trim(),
                AddressCountry = GetObjectString(addr, "addressCountry")?.Trim()
            };
        }

        var sameAs = new List<string>();
        if (org.TryGetProperty("sameAs", out var same) && same.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in same.EnumerateArray())
            {
                var url = ReadString(item)?.Trim();
                if (!string.IsNullOrWhiteSpace(url))
                    sameAs.Add(url);
            }
        }

        return new ZestOrganizationSettings
        {
            Name = GetObjectString(org, "name")?.Trim(),
            Description = GetObjectString(org, "description")?.Trim(),
            Telephone = GetObjectString(org, "telephone")?.Trim(),
            Email = GetObjectString(org, "email")?.Trim(),
            LogoUrl = GetObjectString(org, "logoUrl")?.Trim(),
            Address = address,
            SameAs = sameAs
        };
    }

    public ZestFloatingContactSettings GetFloatingContact()
    {
        if (_chrome is null || _chrome.Value.ValueKind != JsonValueKind.Object
            || !_chrome.Value.TryGetProperty("floatingContact", out var fab)
            || fab.ValueKind != JsonValueKind.Object)
        {
            // Geriye uyum: eski belgelerde blok yoksa tel+WA açık stub.
            return new ZestFloatingContactSettings
            {
                Enabled = true,
                AriaLabel = "Hızlı iletişim",
                Tel = new ZestFloatingContactSlot
                {
                    Enabled = true,
                    Href = "tel:",
                    Label = "Ara",
                    AriaLabel = "Telefon ile ara"
                },
                WhatsApp = new ZestFloatingContactSlot
                {
                    Enabled = true,
                    Href = "https://wa.me/",
                    Label = "WhatsApp",
                    AriaLabel = "WhatsApp ile yaz"
                },
                Mailto = new ZestFloatingContactSlot { Enabled = false }
            };
        }

        return new ZestFloatingContactSettings
        {
            Enabled = IsTruthy(GetObjectString(fab, "enabled"), defaultWhenMissing: true, fab, "enabled"),
            AriaLabel = GetObjectString(fab, "ariaLabel")?.Trim() ?? "Hızlı iletişim",
            Tel = ReadSlot(fab, "tel", defaultEnabled: true, defaultHref: "tel:", defaultLabel: "Ara", defaultAria: "Telefon ile ara"),
            WhatsApp = ReadSlot(fab, "whatsApp", defaultEnabled: true, defaultHref: "https://wa.me/", defaultLabel: "WhatsApp", defaultAria: "WhatsApp ile yaz"),
            Mailto = ReadSlot(fab, "mailto", defaultEnabled: false, defaultHref: "mailto:", defaultLabel: "E-posta", defaultAria: "E-posta gönder")
        };
    }

    private static ZestFloatingContactSlot ReadSlot(
        JsonElement parent,
        string name,
        bool defaultEnabled,
        string defaultHref,
        string defaultLabel,
        string defaultAria)
    {
        if (!parent.TryGetProperty(name, out var slot) || slot.ValueKind != JsonValueKind.Object)
        {
            return new ZestFloatingContactSlot
            {
                Enabled = defaultEnabled,
                Href = defaultHref,
                Label = defaultLabel,
                AriaLabel = defaultAria
            };
        }

        return new ZestFloatingContactSlot
        {
            Enabled = IsTruthy(GetObjectString(slot, "enabled"), defaultWhenMissing: defaultEnabled, slot, "enabled"),
            Href = GetObjectString(slot, "href")?.Trim() ?? defaultHref,
            Label = GetObjectString(slot, "label")?.Trim() ?? defaultLabel,
            AriaLabel = GetObjectString(slot, "ariaLabel")?.Trim() ?? defaultAria
        };
    }

    private static string? ReadString(JsonElement prop) =>
        prop.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => prop.GetString(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Number => prop.GetRawText(),
            _ => prop.GetRawText()
        };

    private static string? GetObjectString(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var prop))
            return null;
        return ReadString(prop);
    }

    private static bool IsTruthy(
        string? value,
        bool defaultWhenMissing,
        JsonElement obj,
        string propertyName)
    {
        if (!obj.TryGetProperty(propertyName, out var prop))
            return defaultWhenMissing;

        return prop.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.String => !string.IsNullOrWhiteSpace(value)
                                   && (value.Equals("true", StringComparison.OrdinalIgnoreCase)
                                       || value.Equals("1", StringComparison.Ordinal)
                                       || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
                                       || value.Equals("on", StringComparison.OrdinalIgnoreCase)),
            JsonValueKind.Number => prop.TryGetInt32(out var n) && n != 0,
            _ => defaultWhenMissing
        };
    }
}
