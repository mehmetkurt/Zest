namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Ortak asset türü — Module / Widget / Theme <c>assets[].kind</c>.
/// Bilinmeyen değerler parse sırasında güvenli skip edilir.
/// </summary>
public enum ZestAssetKind
{
    Css = 0,
    Js = 1,
    Image = 2,
    Font = 3
}
