using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Persistence.Mongo;
using codeislife.Zest.Modules.Contents.ContentTypes;
using EphemeralMongo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class MongoPersistenceTests
{
    [Fact]
    public async Task Pages_media_forms_content_types_panes_and_ledger_survive_reload()
    {
        await using var harness = await MongoHarness.CreateAsync();

        var pageId = Guid.Empty;
        var mediaId = Guid.Empty;
        var formId = Guid.Empty;
        var contentTypeId = Guid.Empty;
        var paneId = Guid.Empty;
        var submissionId = Guid.Empty;

        {
            var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
            var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
            var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
            var contentTypes = harness.Services.GetRequiredService<IContentTypeRepository>();
            var panes = harness.Services.GetRequiredService<IPaneAssignmentRepository>();
            var submissions = harness.Services.GetRequiredService<IFormSubmissionRepository>();
            var ledger = harness.Services.GetRequiredService<IMigrationLedger>();
            var themes = harness.Services.GetRequiredService<IActiveThemeStore>();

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

            var submission = FormSubmission.Create(
                form.Id,
                form.Slug,
                new Dictionary<string, string> { ["name"] = "Zest" });
            await submissions.AddAsync(submission);
            submissionId = submission.Id;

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
            themes.SetActiveThemeId("Zest.Theme.Default");
        }

        {
            var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
            var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
            var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
            var contentTypes = harness.Services.GetRequiredService<IContentTypeRepository>();
            var panes = harness.Services.GetRequiredService<IPaneAssignmentRepository>();
            var submissions = harness.Services.GetRequiredService<IFormSubmissionRepository>();
            var ledger = harness.Services.GetRequiredService<IMigrationLedger>();
            var themes = harness.Services.GetRequiredService<IActiveThemeStore>();

            var page = await pages.GetByIdAsync(pageId);
            Assert.NotNull(page);
            Assert.Equal("kalici", page!.Slug);
            Assert.NotNull(page.Live);
            Assert.Single(page.Revisions);

            Assert.NotNull(await media.GetByIdAsync(mediaId));
            Assert.NotNull(await forms.GetByIdAsync(formId));

            var loadedSubmission = await submissions.GetByIdAsync(submissionId);
            Assert.NotNull(loadedSubmission);
            Assert.Equal("Zest", loadedSubmission!.Values["name"]);

            Assert.NotNull(await contentTypes.GetByIdAsync(contentTypeId));
            Assert.NotNull(await panes.GetByIdAsync(paneId));
            Assert.True(await ledger.HasAsync("core.001.baseline"));
            Assert.Equal("Zest.Theme.Default", themes.GetActiveThemeId());
            Assert.Null(harness.Services.GetService<IDbContextFactory<ZestDbContext>>());
        }
    }

    [Fact]
    public async Task Mongo_initializer_seeds_home_contact_and_system_types()
    {
        await using var harness = await MongoHarness.CreateAsync(runInitializer: true);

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

    private sealed class MongoHarness : IAsyncDisposable
    {
        private readonly IMongoRunner _runner;
        public required ServiceProvider Services { get; init; }

        private MongoHarness(IMongoRunner runner) => _runner = runner;

        public static async Task<MongoHarness> CreateAsync(bool runInitializer = false)
        {
            var runner = await MongoRunner.RunAsync().ConfigureAwait(false);
            var cs = $"{runner.ConnectionString.TrimEnd('/')}/zest_tests";

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Zest:Persistence:Provider"] = "MongoDb",
                    ["ConnectionStrings:Zest"] = cs
                })
                .Build();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddZestPersistence(config);
            services.AddZestContentTypeSeedContributor<ContentsContentTypeSeedContributor>();

            var provider = services.BuildServiceProvider();
            Assert.NotNull(provider.GetService<ZestMongoContext>());

            if (runInitializer)
            {
                var initializer = new MongoZestInitializer(
                    provider.GetRequiredService<IServiceScopeFactory>(),
                    Options.Create(new ZestMigrationOptions { RunMigrationsOnStartup = true, MigratorHostId = "" }),
                    Options.Create(new ZestSharedCmsOptions { HostId = "Admin" }),
                    provider.GetRequiredService<ILogger<MongoZestInitializer>>());
                await initializer.StartAsync(CancellationToken.None).ConfigureAwait(false);
            }

            return new MongoHarness(runner) { Services = provider };
        }

        public async ValueTask DisposeAsync()
        {
            await Services.DisposeAsync().ConfigureAwait(false);
            _runner.Dispose();
        }
    }
}
