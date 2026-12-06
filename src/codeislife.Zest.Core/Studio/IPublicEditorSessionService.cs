namespace codeislife.Zest.Core.Studio;

/// <summary>
/// Public storefront üzerinde yetkili editör oturumu (HMAC kısa ömürlü token).
/// Dual-host: Admin bridge → Public cookie; ERP/Odoo auth parity yok.
/// </summary>
public interface IPublicEditorSessionService
{
    /// <summary>Oturum token’ı üretir (pageId bağlanabilir; genel oturum için <see cref="SessionScope"/>).</summary>
    string Issue(string scope = SessionScope, DateTimeOffset? utcNow = null);

    bool TryValidate(string token, out PublicEditorSessionPayload? payload, DateTimeOffset? utcNow = null);

    /// <summary>Genel public editör oturumu scope değeri.</summary>
    public const string SessionScope = "__public_editor__";
}

/// <summary>Doğrulanmış public editör oturumu.</summary>
public sealed record PublicEditorSessionPayload(string Scope, DateTimeOffset ExpiresAtUtc);
