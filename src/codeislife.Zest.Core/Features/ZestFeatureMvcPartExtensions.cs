using System.Reflection;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Feature RCL MVC ApplicationPart kaydı — Admin host’ta controller/view keşfi;
/// Public (MVC yok) no-op.
/// </summary>
public static class ZestFeatureMvcPartExtensions
{
    /// <summary>
    /// Verilen assembly’yi <see cref="ApplicationPartManager"/>’a <see cref="AssemblyPart"/> olarak ekler.
    /// Host <c>AddControllersWithViews</c> kaydetmediyse (Public) sessiz no-op.
    /// Aynı assembly tekrar eklenmez.
    /// </summary>
    /// <returns>
    /// <c>true</c> eklendiyse; <c>false</c> MVC yoksa veya zaten kayıtlıysa.
    /// </returns>
    public static bool AddZestFeatureMvcPart(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        var descriptor = services.FirstOrDefault(sd => sd.ServiceType == typeof(ApplicationPartManager));
        if (descriptor?.ImplementationInstance is not ApplicationPartManager manager)
            return false;

        if (manager.ApplicationParts.OfType<AssemblyPart>().Any(p => p.Assembly == assembly))
            return false;

        manager.ApplicationParts.Add(new AssemblyPart(assembly));
        return true;
    }

    /// <summary>
    /// <typeparamref name="TFeature"/> assembly’sini MVC ApplicationPart olarak kaydeder.
    /// </summary>
    public static bool AddZestFeatureMvcPart<TFeature>(this IServiceCollection services)
        where TFeature : class, IZestFeature
        => services.AddZestFeatureMvcPart(typeof(TFeature).Assembly);
}
