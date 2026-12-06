using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Themes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Persistence.Mongo;

/// <summary>
/// Mongo startup: indexes + shared seed (EF Migrate yok).
/// Seed gövdesi <see cref="ZestDbInitializer"/> static metotlarını yeniden kullanır.
/// CPH-M1: tek migrator gate.
/// </summary>
public sealed class MongoZestInitializer(
    IServiceScopeFactory scopeFactory,
    IOptions<ZestMigrationOptions> migrationOptions,
    IOptions<ZestSharedCmsOptions> sharedCmsOptions,
    ILogger<MongoZestInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var runMigrate = ZestStartupMigrationGate.ShouldRunMigrations(
            migrationOptions.Value,
            sharedCmsOptions.Value,
            logger);

        if (!runMigrate && !migrationOptions.Value.RunSeedWhenSkippingMigrate)
        {
            logger.LogInformation("MongoZestInitializer atlandı (non-migrator host).");
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var mongo = scope.ServiceProvider.GetRequiredService<ZestMongoContext>();

        if (runMigrate)
        {
            logger.LogInformation("Ensuring Mongo CMS indexes for Zest…");
            await mongo.EnsureIndexesAsync(cancellationToken).ConfigureAwait(false);
        }

        var pages = scope.ServiceProvider.GetRequiredService<IDynamicPageRepository>();
        var forms = scope.ServiceProvider.GetRequiredService<IFormDefinitionRepository>();
        var contentTypes = scope.ServiceProvider.GetRequiredService<IContentTypeRepository>();
        var catalog = scope.ServiceProvider.GetRequiredService<ICatalogEntryRepository>();
        var panes = scope.ServiceProvider.GetRequiredService<IPaneAssignmentRepository>();
        var activeThemes = scope.ServiceProvider.GetRequiredService<IActiveThemeStore>();
        var ctSeeds = scope.ServiceProvider.GetServices<IContentTypeSeedContributor>();

        await ZestDbInitializer.SeedHomePageAsync(pages, cancellationToken).ConfigureAwait(false);
        await ZestDbInitializer.SeedContactFormAsync(forms, cancellationToken).ConfigureAwait(false);
        await ZestDbInitializer.SeedQuoteFormAsync(forms, cancellationToken).ConfigureAwait(false);
        await ZestDbInitializer.SeedPartnerFormAsync(forms, cancellationToken).ConfigureAwait(false);
        await ZestDbInitializer.SeedContentTypesAsync(contentTypes, ctSeeds, cancellationToken)
            .ConfigureAwait(false);
        await ZestDbInitializer.SeedCatalogAsync(catalog, cancellationToken).ConfigureAwait(false);
        await ZestDbInitializer.SeedPaneAssignmentsAsync(panes, cancellationToken).ConfigureAwait(false);
        ZestDbInitializer.SeedActiveTheme(activeThemes, scope.ServiceProvider);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
