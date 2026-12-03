namespace codeislife.Zest.Core.Forms;

/// <summary>Notify kapalı / config yok — no-op.</summary>
public sealed class NoOpFormSubmissionNotifier : IFormSubmissionNotifier
{
    public Task NotifyAsync(
        FormDefinitionDocument definition,
        FormSubmissionDocument submission,
        CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
