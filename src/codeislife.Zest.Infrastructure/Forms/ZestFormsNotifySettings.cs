using codeislife.Zest.Core.Forms;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Forms;

/// <inheritdoc />
public sealed class ZestFormsNotifySettings(
    IOptions<ZestFormsNotifyOptions> baseline,
    IZestFormsNotifySettingsStore store) : IZestFormsNotifySettings
{
    public ZestFormsNotifyOptions GetEffective()
        => store.GetOverlay() ?? baseline.Value.Clone();
}
