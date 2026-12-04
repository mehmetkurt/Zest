using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.ContentTypes;
using codeislife.Zest.Infrastructure.Forms;
using codeislife.Zest.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>EF-backed CMS store DI — Sqlite + (ileride) PostgreSql registrar paylaşır.</summary>
internal static class ZestPersistenceStoreRegistration
{
    public static void AddEfCmsStores(IServiceCollection services)
    {
        services.AddSingleton<IDynamicPageRepository, EfDynamicPageRepository>();
        services.AddSingleton<IMediaAssetRepository, EfMediaAssetRepository>();
        services.AddSingleton<IFormDefinitionRepository, EfFormDefinitionRepository>();
        services.AddSingleton<IFormSubmissionRepository, EfFormSubmissionRepository>();
        services.AddSingleton<IContentTypeRepository, EfContentTypeRepository>();
        services.AddSingleton<IContentTypeRegistry, ContentTypeRegistry>();
        services.AddSingleton<ICatalogEntryRepository, EfCatalogEntryRepository>();
        services.AddSingleton<ICatalogStore, CatalogStore>();
        services.AddSingleton<CatalogPublicHtmlRenderer>();
        services.AddSingleton<ProjectPublicHtmlRenderer>();
        services.AddSingleton<ArticlePublicHtmlRenderer>();
        services.AddSingleton<QuoteFormPublicHtmlRenderer>();
        services.AddSingleton<SecondaryFormPublicHtmlRenderer>();
        services.AddSingleton<IPaneAssignmentRepository, EfPaneAssignmentRepository>();
        services.AddSingleton<IActiveThemeStore, EfActiveThemeStore>();
        services.AddSingleton<IZestSiteSettingsStore, EfZestSiteSettingsStore>();
        services.AddSingleton<IZestFormsNotifySettingsStore, EfZestFormsNotifySettingsStore>();
        services.AddSingleton<IMigrationLedger, EfMigrationLedger>();
        services.AddHostedService<ZestDbInitializer>();
    }
}
