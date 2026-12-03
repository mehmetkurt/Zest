using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// Startup: EF <c>Migrate</c> (EnsureCreated yok) + Contents/Forms seed.
/// Kör update-pipeline / schema auto-update yok.
/// </summary>
public sealed class ZestDbInitializer(
    IServiceScopeFactory scopeFactory,
    ILogger<ZestDbInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        logger.LogInformation("Applying EF migrations for ZestDbContext…");
        await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        var pages = scope.ServiceProvider.GetRequiredService<IDynamicPageRepository>();
        var forms = scope.ServiceProvider.GetRequiredService<IFormDefinitionRepository>();
        await SeedHomePageAsync(pages, cancellationToken).ConfigureAwait(false);
        await SeedContactFormAsync(forms, cancellationToken).ConfigureAwait(false);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    internal static async Task SeedHomePageAsync(
        IDynamicPageRepository repository,
        CancellationToken cancellationToken)
    {
        const string homeSlug = "home";
        var existing = await repository.GetBySlugAsync(homeSlug, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return;

        var page = DynamicPage.Create("Ana Sayfa", homeSlug);
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget
        {
            Type = "heading",
            ConfigJson = "{\"text\":\"Zest\"}"
        });
        cell.Widgets.Add(new PageWidget
        {
            Type = "text",
            ConfigJson = "{\"text\":\"Live DynamicPage · tema zone’ları\"}"
        });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        page.SaveDraft("Ana Sayfa", homeSlug, canvas);
        page.Publish("seed");

        try
        {
            await repository.AddAsync(page, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    internal static async Task SeedContactFormAsync(
        IFormDefinitionRepository repository,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetBySlugAsync("iletisim", cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return;

        var seed = FormDefinition.Create(
            name: "İletişim",
            slug: "iletisim",
            description: "Varsayılan iletişim formu (seed).",
            fields:
            [
                FormField.Create("name", "Ad Soyad", FormFieldType.Text, required: true, sortOrder: 1),
                FormField.Create("email", "E-posta", FormFieldType.Email, required: true, sortOrder: 2),
                FormField.Create("message", "Mesaj", FormFieldType.TextArea, required: true, sortOrder: 3)
            ],
            publish: true);

        try
        {
            await repository.AddAsync(seed, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }
}
