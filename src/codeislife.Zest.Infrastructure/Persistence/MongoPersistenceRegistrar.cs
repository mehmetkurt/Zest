using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Persistence;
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
using codeislife.Zest.Infrastructure.Persistence.Mongo;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// MongoDB document CMS store — Domain interfaces; EF <see cref="ZestDbContext"/> yok.
/// </summary>
public sealed class MongoPersistenceRegistrar : IZestPersistenceRegistrar
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.MongoDb;

    public void Register(IServiceCollection services, ZestPersistenceRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        var cs = context.ConnectionString;
        services.AddSingleton(_ => new ZestMongoContext(cs));

        services.AddSingleton<IDynamicPageRepository, MongoDynamicPageRepository>();
        services.AddSingleton<IMediaAssetRepository, MongoMediaAssetRepository>();
        services.AddSingleton<IFormDefinitionRepository, MongoFormDefinitionRepository>();
        services.AddSingleton<IFormSubmissionRepository, MongoFormSubmissionRepository>();
        services.AddSingleton<IContentTypeRepository, MongoContentTypeRepository>();
        services.AddSingleton<IContentTypeRegistry, ContentTypeRegistry>();
        services.AddSingleton<ICatalogEntryRepository, MongoCatalogEntryRepository>();
        services.AddSingleton<ICatalogStore, CatalogStore>();
        services.AddSingleton<CatalogPublicHtmlRenderer>();
        services.AddSingleton<ProjectPublicHtmlRenderer>();
        services.AddSingleton<ArticlePublicHtmlRenderer>();
        services.AddSingleton<QuoteFormPublicHtmlRenderer>();
        services.AddSingleton<SecondaryFormPublicHtmlRenderer>();
        services.AddSingleton<IPaneAssignmentRepository, MongoPaneAssignmentRepository>();
        services.AddSingleton<IActiveThemeStore, MongoActiveThemeStore>();
        services.AddSingleton<IZestSiteSettingsStore, MongoZestSiteSettingsStore>();
        services.AddSingleton<IZestFormsNotifySettingsStore, MongoZestFormsNotifySettingsStore>();
        services.AddSingleton<IMigrationLedger, MongoMigrationLedger>();
        services.AddHostedService<MongoZestInitializer>();
    }
}
