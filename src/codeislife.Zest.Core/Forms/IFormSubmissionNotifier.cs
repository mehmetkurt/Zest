namespace codeislife.Zest.Core.Forms;

/// <summary>
/// Form gönderimi sonrası outbound (e-posta / webhook) — best-effort; asla throw etmez.
/// </summary>
public interface IFormSubmissionNotifier
{
    Task NotifyAsync(
        FormDefinitionDocument definition,
        FormSubmissionDocument submission,
        CancellationToken cancellationToken = default);
}
