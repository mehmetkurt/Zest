using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Expand–Migrate–Contract aşaması (ZD §7 / ZD-EMC).
/// Contract varsayılan olarak preflight’ta reddedilir (AllowContract opt-in).
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ZestSchemaPhase
{
    /// <summary>Belirtilmedi — EMC checklist atlanır (yalnız requiredSchemaVersion).</summary>
    None = 0,

    /// <summary>Geriye uyumlu şema genişletme; eski+yeni process aynı DB.</summary>
    Expand = 1,

    /// <summary>Veri backfill / migrate job; Expand ledger’da olmalı.</summary>
    Migrate = 2,

    /// <summary>Eski kolon/alan kaldırma — rollback penceresi kapalı + drain sonrası.</summary>
    Contract = 3
}
