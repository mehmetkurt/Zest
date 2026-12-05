using codeislife.Zest.Core.Media;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Modules.Contents.Admin.Media;

/// <summary>
/// Katalog publish yolunda alt envanter soft uyarısı veya hard blok.
/// Host <c>MediaAltPublishGuard</c> ile aynı sözleşme; Feature sınırı için Contents içinde.
/// </summary>
public static class CatalogMediaAltPublishGuard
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
