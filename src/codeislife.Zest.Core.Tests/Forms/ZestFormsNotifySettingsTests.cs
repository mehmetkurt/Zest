using codeislife.Zest.Core.Forms;
using codeislife.Zest.Infrastructure.Forms;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Forms;

/// <summary>Phase 8 madde 3 — Forms Notify Admin overlay + effective settings.</summary>
public sealed class ZestFormsNotifySettingsTests
{
    [Fact]
    public void Effective_uses_appsettings_when_no_overlay()
    {
        var store = new InMemoryZestFormsNotifySettingsStore();
        var baseline = Options.Create(new ZestFormsNotifyOptions
        {
            Enabled = false,
            WebhookUrl = "https://hook.example/baseline"
        });
        var settings = new ZestFormsNotifySettings(baseline, store);

        var effective = settings.GetEffective();
        Assert.False(effective.Enabled);
        Assert.Equal("https://hook.example/baseline", effective.WebhookUrl);
        Assert.Null(store.GetOverlay());
    }

    [Fact]
    public void Effective_prefers_admin_overlay()
    {
        var store = new InMemoryZestFormsNotifySettingsStore();
        store.SaveOverlay(new ZestFormsNotifyOptions
        {
            Enabled = true,
            WebhookUrl = "https://hook.example/overlay",
            WebhookTimeoutSeconds = 8,
            Email = new ZestFormsNotifyEmailOptions
            {
                Enabled = true,
                From = "ops@example.com",
                To = ["a@example.com"],
                SmtpHost = "smtp.example.com",
                SmtpPassword = "secret"
            }
        });

        var baseline = Options.Create(new ZestFormsNotifyOptions
        {
            Enabled = false,
            WebhookUrl = "https://hook.example/baseline"
        });
        var settings = new ZestFormsNotifySettings(baseline, store);

        var effective = settings.GetEffective();
        Assert.True(effective.Enabled);
        Assert.Equal("https://hook.example/overlay", effective.WebhookUrl);
        Assert.Equal(8, effective.WebhookTimeoutSeconds);
        Assert.Equal("secret", effective.Email.SmtpPassword);
    }

    [Fact]
    public void Save_clone_isolates_mutations()
    {
        var store = new InMemoryZestFormsNotifySettingsStore();
        var original = new ZestFormsNotifyOptions
        {
            Enabled = true,
            Email = new ZestFormsNotifyEmailOptions { To = ["a@example.com"] }
        };
        store.SaveOverlay(original);
        original.Enabled = false;
        original.Email.To = ["mutated@example.com"];

        var loaded = store.GetOverlay();
        Assert.NotNull(loaded);
        Assert.True(loaded!.Enabled);
        Assert.Equal(["a@example.com"], loaded.Email.To);
    }

    [Fact]
    public void AddZestFormsNotify_registers_effective_settings()
    {
        var services = new ServiceCollection();
        services.AddZestFormsNotify();
        using var provider = services.BuildServiceProvider();

        var settings = provider.GetRequiredService<IZestFormsNotifySettings>();
        var store = provider.GetRequiredService<IZestFormsNotifySettingsStore>();
        Assert.IsType<InMemoryZestFormsNotifySettingsStore>(store);
        Assert.False(settings.GetEffective().Enabled);

        store.SaveOverlay(new ZestFormsNotifyOptions { Enabled = true, WebhookUrl = "https://x" });
        Assert.True(settings.GetEffective().Enabled);
    }
}
