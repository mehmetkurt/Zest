using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Modules.Forms;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Forms;

/// <summary>Phase 7 · form outbound notify — inbox kalır, notify best-effort.</summary>
public sealed class FormSubmissionNotifyTests
{
    [Fact]
    public async Task Submit_invokes_notifier_after_inbox_persist()
    {
        var spy = new SpyNotifier();
        var services = new ServiceCollection();
        new FormsFeature().ConfigureServices(services);
        services.AddSingleton<IFormSubmissionNotifier>(spy);
        await using var provider = services.BuildServiceProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var ok = await runtime.SubmitAsync(ZestFormSeeds.QuoteSlug, new Dictionary<string, string?>
        {
            ["name"] = "Ali",
            ["phone"] = "555",
            ["kvkk"] = "true"
        });

        Assert.True(ok.Succeeded);
        Assert.NotNull(ok.Submission);
        Assert.Equal(1, spy.Calls);
        Assert.Equal(ZestFormSeeds.QuoteSlug, spy.LastDefinition?.Slug);
        Assert.Equal(ok.Submission!.Id, spy.LastSubmission?.Id);

        var inbox = await runtime.ListSubmissionsAsync(ok.Submission.FormId);
        Assert.Contains(inbox, s => s.Id == ok.Submission.Id);
    }

    [Fact]
    public async Task Submit_succeeds_when_notifier_throws()
    {
        var services = new ServiceCollection();
        new FormsFeature().ConfigureServices(services);
        services.AddSingleton<IFormSubmissionNotifier, ThrowingNotifier>();
        await using var provider = services.BuildServiceProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var ok = await runtime.SubmitAsync(ZestFormSeeds.QuoteSlug, new Dictionary<string, string?>
        {
            ["name"] = "Ali",
            ["phone"] = "555",
            ["kvkk"] = "true"
        });

        Assert.True(ok.Succeeded);
        Assert.NotNull(ok.Submission);
        var inbox = await runtime.ListSubmissionsAsync(ok.Submission!.FormId);
        Assert.Contains(inbox, s => s.Id == ok.Submission.Id);
    }

    private sealed class SpyNotifier : IFormSubmissionNotifier
    {
        public int Calls { get; private set; }
        public FormDefinitionDocument? LastDefinition { get; private set; }
        public FormSubmissionDocument? LastSubmission { get; private set; }

        public Task NotifyAsync(
            FormDefinitionDocument definition,
            FormSubmissionDocument submission,
            CancellationToken cancellationToken = default)
        {
            Calls++;
            LastDefinition = definition;
            LastSubmission = submission;
            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingNotifier : IFormSubmissionNotifier
    {
        public Task NotifyAsync(
            FormDefinitionDocument definition,
            FormSubmissionDocument submission,
            CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("notify down");
    }
}
