namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Capability string'leri — yüzey bazlı yetki (WP/Squidex/Platformus ruhu).
/// <c>edit ≠ publish</c>; medya/form/content-type/pane/update ayrı claim.
/// </summary>
public static class ZestPermissions
{
    /// <summary>Sayfa/içerik draft CRUD (Save; yayınlama yok).</summary>
    public const string Edit = "zest.edit";

    /// <summary>Publish / Unpublish / formu yayına alma.</summary>
    public const string Publish = "zest.publish";

    /// <summary>Medya kütüphanesi (upload/regenerate/delete + picker).</summary>
    public const string Media = "zest.media";

    /// <summary>Form tanımları / builder / gönderim listesi.</summary>
    public const string Forms = "zest.forms";

    /// <summary>ContentType registry list/register.</summary>
    public const string ContentTypes = "zest.content-types";

    /// <summary>Global pane/region assignment.</summary>
    public const string Panes = "zest.panes";

    /// <summary>Update/backup pipeline manuel tetik + quarantine.</summary>
    public const string Updates = "zest.updates";

    /// <summary>Ayarlar — tema aktivasyonu + widget enable/disable.</summary>
    public const string Settings = "zest.settings";

    /// <summary>Admin kullanıcı listesi / davet / yetki (CookieStub store; IdP’de IdP birincil).</summary>
    public const string Users = "zest.users";

    /// <summary>Tüm bilinen capability string'leri (sıralı).</summary>
    public static readonly IReadOnlyList<string> All =
    [
        Edit,
        Publish,
        Media,
        Forms,
        ContentTypes,
        Panes,
        Updates,
        Settings,
        Users
    ];

    /// <summary>Editör varsayılanı — publish/updates/settings/users yok.</summary>
    public static readonly IReadOnlyList<string> EditorDefaults =
    [
        Edit,
        Media,
        Forms,
        ContentTypes,
        Panes
    ];

    /// <summary>Yayıncı varsayılanı — editor + publish.</summary>
    public static readonly IReadOnlyList<string> PublisherDefaults =
    [
        Edit,
        Publish,
        Media,
        Forms,
        ContentTypes,
        Panes
    ];

    /// <summary>Yönetici varsayılanı — tüm capability'ler.</summary>
    public static readonly IReadOnlyList<string> AdminDefaults = All;
}
