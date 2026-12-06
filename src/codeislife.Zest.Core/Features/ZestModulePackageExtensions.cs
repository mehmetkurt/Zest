using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Yeni Module paketleri için scaffold yardımcıları (W0) —
/// RCL MVC Part + conventional asset layout sözleşmesi.
/// </summary>
public static class ZestModulePackageExtensions
{
    /// <summary>
    /// BaseModule / genel Feature paketi varsayılanları:
    /// opsiyonel Admin <see cref="ZestFeatureMvcPartExtensions.AddZestFeatureMvcPart"/>.
    /// Static asset’ler <c>zest.module.json</c> <c>assets[]</c> + host <c>AddZestAssetCatalog</c> ile gelir;
    /// paket <c>wwwroot/{admin|public}/…</c> (SWA) taşır.
    /// </summary>
    /// <param name="registerAdminMvcPart">
    /// <c>true</c> → RCL Views/Controllers ApplicationPart (Public host no-op).
    /// </param>
    public static IServiceCollection AddZestBaseModulePackage(
        this IServiceCollection services,
        Assembly assembly,
        bool registerAdminMvcPart = true)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        if (registerAdminMvcPart)
            services.AddZestFeatureMvcPart(assembly);

        return services;
    }

    /// <summary>
    /// WidgetModule paketi: MVC Part genelde kapalı; strategy DI ayrı
    /// (<c>AddZestWidgetStrategy</c>). Asset’ler widget/module <c>assets[]</c> ile catalog’a girer.
    /// </summary>
    public static IServiceCollection AddZestWidgetModulePackage(
        this IServiceCollection services,
        Assembly assembly,
        bool registerAdminMvcPart = false)
        => services.AddZestBaseModulePackage(assembly, registerAdminMvcPart);

    /// <summary>
    /// PaymentModule paketi: Admin settings UI varsa MVC Part açılabilir.
    /// </summary>
    public static IServiceCollection AddZestPaymentModulePackage(
        this IServiceCollection services,
        Assembly assembly,
        bool registerAdminMvcPart = false)
        => services.AddZestBaseModulePackage(assembly, registerAdminMvcPart);
}
