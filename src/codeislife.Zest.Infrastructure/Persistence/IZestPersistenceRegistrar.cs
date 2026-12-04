using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// Provider-özel DI kaydı — DbContext / document client + Domain store impl.
/// Host <see cref="ZestPersistenceServiceCollectionExtensions.AddZestPersistence"/> seçer.
/// </summary>
public interface IZestPersistenceRegistrar
{
    /// <summary>Bu registrar’ın karşıladığı provider.</summary>
    ZestPersistenceProvider Provider { get; }

    /// <summary>
    /// CMS kalıcılık servislerini kaydeder.
    /// Desteklenmeyen / henüz tamamlanmamış provider’lar <see cref="NotSupportedException"/> fırlatır.
    /// </summary>
    void Register(IServiceCollection services, ZestPersistenceRegistrationContext context);
}
