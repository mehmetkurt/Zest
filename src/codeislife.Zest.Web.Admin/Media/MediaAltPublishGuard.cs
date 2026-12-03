using codeislife.Zest.Core.Media;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Media;

/// <summary>
/// Sayfa/katalog publish yolunda alt envanter soft uyarısı veya hard blok.
/// </summary>
public static class MediaAltPublishGuard
{
    /// <returns><c>false</c> → yayın engellendi (<see cref="Controller.TempData"/> Error set).</returns>
    public static async Task<bool> TryAllowAsync(
        Controller controller,
        IMediaAltInventory inventory,
        bool publishing,
        CancellationToken cancellationToken = default)
    {
        if (!publishing)
            return true;

        var advice = await inventory.AdvisePublishAsync(cancellationToken).ConfigureAwait(false);
        if (advice.MissingCount == 0)
            return true;

        if (advice.ShouldBlock)
        {
            controller.TempData["Error"] = advice.Message;
            return false;
        }

        if (!string.IsNullOrWhiteSpace(advice.Message))
            controller.TempData["Warning"] = advice.Message;

        return true;
    }
}
