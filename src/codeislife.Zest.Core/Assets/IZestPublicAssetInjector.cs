namespace codeislife.Zest.Core.Assets;

/// <summary>Public head/body asset contribution (surface=public|both); admin sızdırmaz.</summary>
public interface IZestPublicAssetInjector
{
    /// <summary><c>&lt;link&gt;</c> satırları (css).</summary>
    string RenderCssHtml();

    /// <summary><c>&lt;script defer&gt;</c> satırları (js).</summary>
    string RenderJsHtml();

    Task<string> RenderCssHtmlAsync(CancellationToken cancellationToken = default);

    Task<string> RenderJsHtmlAsync(CancellationToken cancellationToken = default);
}
