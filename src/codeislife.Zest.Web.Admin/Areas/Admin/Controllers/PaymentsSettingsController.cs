using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// PaymentModule stub ayar yüzeyi — canlı gateway yok; CT gömme yok.
/// </summary>
[Area("Admin")]
[Route("admin/settings/payments")]
[Authorize(Policy = ZestAuthPolicies.CanManageSettings)]
public sealed class PaymentsSettingsController(IZestFeatureRegistry features) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Ödeme (stub)";
        ViewData["Nav"] = "settings-payments";

        var modules = features.GetPaymentModules();
        var model = new PaymentsSettingsViewModel
        {
            Providers = modules
                .Select(p => new PaymentProviderRow
                {
                    FeatureId = p.Manifest.Id,
                    ProviderId = p.ProviderId,
                    DisplayName = p.DisplayName,
                    Version = p.Manifest.Version,
                    Capabilities = p.Capabilities.ToArray(),
                    IsActive = p is ZestFeatureBase { IsActive: true }
                })
                .ToArray()
        };

        return View(model);
    }
}

public sealed class PaymentsSettingsViewModel
{
    public required IReadOnlyList<PaymentProviderRow> Providers { get; init; }
}

public sealed class PaymentProviderRow
{
    public required string FeatureId { get; init; }
    public required string ProviderId { get; init; }
    public required string DisplayName { get; init; }
    public required string Version { get; init; }
    public required IReadOnlyList<string> Capabilities { get; init; }
    public bool IsActive { get; init; }
}
