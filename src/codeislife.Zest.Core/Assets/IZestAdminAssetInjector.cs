namespace codeislife.Zest.Core.Assets;

/// <summary>Admin layout head/body asset contribution (surface=admin|both).</summary>
public interface IZestAdminAssetInjector
{
    /// <summary><c>&lt;link&gt;</c> satırları (css).</summary>
    string RenderCssHtml();

    /// <summary><c>&lt;script type="module"&gt;</c> satırları (js).</summary>
    string RenderJsHtml();

    Task<string> RenderCssHtmlAsync(CancellationToken cancellationToken = default);

    Task<string> RenderJsHtmlAsync(CancellationToken cancellationToken = default);
}
