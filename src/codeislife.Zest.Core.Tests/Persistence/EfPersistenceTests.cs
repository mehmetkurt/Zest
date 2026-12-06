using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.ContentTypes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Contents.ContentTypes;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class EfPersistenceTests
{
    [Fact]
    public async Task Pages_media_forms_content_types_panes_and_ledger_survive_new_context()
    {
        await using var harness = await SqliteHarness.CreateAsync();

        var pageId = Guid.Empty;
        var mediaId = Guid.Empty;
        var formId = Guid.Empty;
        var contentTypeId = Guid.Empty;
        var paneId = Guid.Empty;

        {
            var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
            var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
            var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
            var contentTypes = harness.Services.GetRequiredService<IContentTypeRepository>();
            var panes = harness.Services.GetRequiredService<IPaneAssignmentRepository>();
            var submissions = harness.Services.GetRequiredService<IFormSubmissionRepository>();
            var ledger = harness.Services.GetRequiredService<IMigrationLedger>();

            var page = DynamicPage.Create("Kalıcı", "kalici");
            page.SaveDraft("Kalıcı", "kalici", BuildCanvas("heading", "{\"t\":1}"));
            page.Publish("v1");
            await pages.AddAsync(page);
            pageId = page.Id;

            var asset = MediaAsset.Create("logo.png", "image/png", 12, title: "Logo");
            await media.AddAsync(asset);
            mediaId = asset.Id;

            var form = FormDefinition.Create(
                "Demo",
                "demo",
                fields: [FormField.Create("name", "Ad", FormFieldType.Text, required: true)]);
            await forms.AddAsync(form);
            formId = form.Id;

            await submissions.AddAsync(FormSubmission.Create(
                form.Id,
                form.Slug,
                new Dictionary<string, string> { ["name"] = "Zest" }));

            var contentType = ContentTypeDefinition.Create(
                "widget-pack",
                "Widget Pack",
                fields: [ContentTypeField.Create("label", "Etiket")]);
            await contentTypes.AddAsync(contentType);
            contentTypeId = contentType.Id;

            var pane = PaneAssignment.Create(
                "Sidebar",
                "text",
                "{\"text\":\"Kalıcı pane\"}",
                sortOrder: 1);
            await panes.AddAsync(pane);
            paneId = pane.Id;

            await ledger.RecordAsync("core.001.baseline", "0.1.0");
        }

        // Yeni factory scope — aynı SQLite dosyası
        {
            var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
            var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
            var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
            var contentTypes = harness.Services.GetRequiredService<IContentTypeRepository>();
            var panes = harness.Services.GetRequiredService<IPaneAssignmentRepository>();
            var submissions = harness.Services.GetRequiredService<IFormSubmissionRepository>();
            var ledger = harness.Services.GetRequiredService<IMigrationLedger>();

            var page = await pages.GetByIdAsync(pageId);
            Assert.NotNull(page);
            Assert.Equal("kalici", page!.Slug);
            Assert.NotNull(page.Live);
            Assert.Single(page.Revisions);

            Assert.NotNull(await media.GetByIdAsync(mediaId));

            var form = await forms.GetBySlugAsync("demo");
            Assert.NotNull(form);
            Assert.Equal(formId, form!.Id);

            var list = await submissions.ListByFormIdAsync(formId);
            Assert.Single(list);
            Assert.Equal("Zest", list[0].Values["name"]);

            var contentType = await contentTypes.GetByAliasAsync("widget-pack");
            Assert.NotNull(contentType);
            Assert.Equal(contentTypeId, contentType!.Id);
            Assert.Single(contentType.Fields);

            var pane = await panes.GetByIdAsync(paneId);
            Assert.NotNull(pane);
            Assert.Equal("Sidebar", pane!.ZoneId);
            Assert.Equal("text", pane.WidgetType);

            Assert.True(await ledger.HasAsync("core.001.baseline"));
            Assert.Single(await ledger.ListAsync());
        }
    }

    [Fact]
    public async Task Feature_tryadd_keeps_ef_repositories_when_persistence_registered_first()
    {
        await using var harness = await SqliteHarness.CreateAsync(registerFeatures: true);

        Assert.IsType<Infrastructure.Persistence.Repositories.EfDynamicPageRepository>(
            harness.Services.GetRequiredService<IDynamicPageRepository>());
        Assert.IsType<Infrastructure.Persistence.Repositories.EfMediaAssetRepository>(
            harness.Services.GetRequiredService<IMediaAssetRepository>());
        Assert.IsType<Infrastructure.Persistence.Repositories.EfFormDefinitionRepository>(
            harness.Services.GetRequiredService<IFormDefinitionRepository>());
        Assert.IsType<Infrastructure.Persistence.Repositories.EfContentTypeRepository>(
            harness.Services.GetRequiredService<IContentTypeRepository>());
        Assert.IsType<Infrastructure.Persistence.Repositories.EfPaneAssignmentRepository>(
            harness.Services.GetRequiredService<IPaneAssignmentRepository>());
        Assert.IsType<Infrastructure.Persistence.Repositories.EfMigrationLedger>(
            harness.Services.GetRequiredService<IMigrationLedger>());
        Assert.IsType<Infrastructure.Persistence.Repositories.EfActiveThemeStore>(
            harness.Services.GetRequiredService<IActiveThemeStore>());
    }

    [Fact]
    public async Task Publish_after_create_persists_new_revisions_on_update()
    {
        await using var harness = await SqliteHarness.CreateAsync();
        var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();

        var page = DynamicPage.Create("Rev Persist", "rev-persist");
        await pages.AddAsync(page);

        page = (await pages.GetByIdAsync(page.Id))!;
        page.SaveDraft("Rev Persist", "rev-persist", BuildCanvas("heading", "{\"t\":1}"));
        await pages.UpdateAsync(page);

        page = (await pages.GetByIdAsync(page.Id))!;
        page.Publish("v1");
        await pages.UpdateAsync(page);

        page = (await pages.GetByIdAsync(page.Id))!;
        Assert.Single(page.Revisions);
        Assert.Equal(1, page.LatestRevisionNumber);

        page.SaveDraft("Rev Persist", "rev-persist", BuildCanvas("text", "{\"t\":2}"));
        page.Publish("v2");
        await pages.UpdateAsync(page);

        page = (await pages.GetByIdAsync(page.Id))!;
        Assert.Equal(2, page.Revisions.Count);
        Assert.Equal(2, page.LatestRevisionNumber);

        var first = page.Revisions[0];
        page.RestoreRevision(first.Id);
        await pages.UpdateAsync(page);

        page = (await pages.GetByIdAsync(page.Id))!;
        Assert.Equal("heading", page.Draft.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Equal("text", page.Live!.Rows[0].Cells[0].Widgets[0].Type);
        Assert.Equal(2, page.Revisions.Count);
    }

    [Fact]
    public async Task Initializer_migrates_and_seeds_home_contact_content_types_and_panes()
    {
        await using var harness = await SqliteHarness.CreateAsync(runInitializer: true);

        var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
        var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
        var contentTypes = harness.Services.GetRequiredService<IContentTypeRepository>();
        var panes = harness.Services.GetRequiredService<IPaneAssignmentRepository>();

        var home = await pages.GetBySlugAsync("home");
        Assert.NotNull(home);
        Assert.NotNull(home!.Live);

        var contact = await forms.GetBySlugAsync("iletisim");
        Assert.NotNull(contact);
        Assert.True(contact!.IsPublished);

        var pageType = await contentTypes.GetByAliasAsync("page");
        Assert.NotNull(pageType);
        Assert.True(pageType!.UsesCanvas);
        Assert.True(pageType.IsSystem);

        var article = await contentTypes.GetByAliasAsync(ZestCatalogAliases.Article);
        Assert.NotNull(article);
        Assert.Equal(6, article!.Fields.Count);

        var sidebar = await panes.ListByZoneAsync("Sidebar");
        Assert.Single(sidebar);
        Assert.Equal("text", sidebar[0].WidgetType);
        Assert.Contains("pane assignment", sidebar[0].ConfigJson, StringComparison.OrdinalIgnoreCase);
    }

    private static PageCanvas BuildCanvas(string type, string config)
    {
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget { Type = type, ConfigJson = config });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        return canvas;
    }

    private sealed class SqliteHarness : IAsyncDisposable
    {
        private readonly SqliteConnection _keepAlive;
        public required ServiceProvider Services { get; init; }

        private SqliteHarness(SqliteConnection keepAlive) => _keepAlive = keepAlive;

        public static async Task<SqliteHarness> CreateAsync(
            bool registerFeatures = false,
            bool runInitializer = false)
        {
            var keepAlive = new SqliteConnection("Data Source=:memory:");
            await keepAlive.OpenAsync();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddZestInfrastructureStubs(includeInMemoryLedger: false);
            services.AddDbContextFactory<ZestDbContext>(options =>
                options.UseZestSqlite(keepAlive));
            services.AddSingleton<IDynamicPageRepository, Infrastructure.Persistence.Repositories.EfDynamicPageRepository>();
            services.AddSingleton<IMediaAssetRepository, Infrastructure.Persistence.Repositories.EfMediaAssetRepository>();
            services.AddSingleton<IFormDefinitionRepository, Infrastructure.Persistence.Repositories.EfFormDefinitionRepository>();
            services.AddSingleton<IFormSubmissionRepository, Infrastructure.Persistence.Repositories.EfFormSubmissionRepository>();
            services.AddSingleton<IContentTypeRepository, Infrastructure.Persistence.Repositories.EfContentTypeRepository>();
            services.AddSingleton<IContentTypeRegistry, ContentTypeRegistry>();
            services.AddSingleton<ICatalogEntryRepository, Infrastructure.Persistence.Repositories.EfCatalogEntryRepository>();
            services.AddSingleton<ICatalogStore, CatalogStore>();
            services.AddSingleton<IPaneAssignmentRepository, Infrastructure.Persistence.Repositories.EfPaneAssignmentRepository>();
            services.AddSingleton<IActiveThemeStore, Infrastructure.Persistence.Repositories.EfActiveThemeStore>();
            services.AddSingleton<IMigrationLedger, Infrastructure.Persistence.Repositories.EfMigrationLedger>();
            services.AddZestContentTypeSeedContributor<ContentsContentTypeSeedContributor>();

            if (registerFeatures)
            {
                new ContentsFeature().ConfigureServices(services);
                new MediaFeature().ConfigureServices(services);
                new FormsFeature().ConfigureServices(services);
            }

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.MigrateAsync();
            }

            if (runInitializer)
            {
                var initializer = new ZestDbInitializer(
                    provider.GetRequiredService<IServiceScopeFactory>(),
                    Options.Create(new ZestMigrationOptions { RunMigrationsOnStartup = true, MigratorHostId = "" }),
                    Options.Create(new ZestSharedCmsOptions { HostId = "Admin" }),
                    provider.GetRequiredService<ILogger<ZestDbInitializer>>());
                await initializer.StartAsync(CancellationToken.None);
            }

            return new SqliteHarness(keepAlive) { Services = provider };
        }

        public async ValueTask DisposeAsync()
        {
            await Services.DisposeAsync();
            await _keepAlive.DisposeAsync();
        }
    }
}
