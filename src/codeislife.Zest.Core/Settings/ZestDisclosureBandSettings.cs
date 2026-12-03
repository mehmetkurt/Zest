namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Public hafif KVKK / çerez-aydınlatma bandı — <c>chrome.disclosureBand</c>.
/// Tam hukuki metin müşteri sorumluluğu; band yalnızca link + kısa not.
/// Banner ≠ form checkbox: band bilgilendirme + dismiss; açık onay (KVKK) form alanında kalır.
/// </summary>
public sealed class ZestDisclosureBandSettings
{
    public bool Enabled { get; init; }

    public string Text { get; init; } = string.Empty;

    public string LinkLabel { get; init; } = "KVKK aydınlatma";

    public string LinkHref { get; init; } = "/kvkk";
}
