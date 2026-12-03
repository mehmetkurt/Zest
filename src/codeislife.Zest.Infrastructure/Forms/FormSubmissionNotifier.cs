using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Forms;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Forms;

/// <summary>
/// Form submit outbound — webhook POST + opsiyonel SMTP; hatalar loglanır, throw yok.
/// </summary>
public sealed class FormSubmissionNotifier(
    IHttpClientFactory httpClientFactory,
    IOptions<ZestFormsNotifyOptions> options,
    ILogger<FormSubmissionNotifier>? logger = null) : IFormSubmissionNotifier
{
    public const string HttpClientName = "zest-forms-notify";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public async Task NotifyAsync(
        FormDefinitionDocument definition,
        FormSubmissionDocument submission,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(submission);

        var opts = options.Value;
        if (!opts.Enabled)
            return;

        try
        {
            await SendWebhookAsync(opts, definition, submission, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Form webhook notify failed for {Slug} {SubmissionId}", definition.Slug, submission.Id);
        }

        try
        {
            await SendEmailAsync(opts, definition, submission, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Form email notify failed for {Slug} {SubmissionId}", definition.Slug, submission.Id);
        }
    }

    private async Task SendWebhookAsync(
        ZestFormsNotifyOptions opts,
        FormDefinitionDocument definition,
        FormSubmissionDocument submission,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(opts.WebhookUrl))
            return;

        var payload = new
        {
            eventType = "form.submission",
            form = new
            {
                id = definition.Id,
                slug = definition.Slug,
                name = definition.Name
            },
            submission = new
            {
                id = submission.Id,
                formId = submission.FormId,
                formSlug = submission.FormSlug,
                values = submission.Values,
                submittedAtUtc = submission.SubmittedAtUtc
            }
        };

        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var timeout = TimeSpan.FromSeconds(Math.Clamp(opts.WebhookTimeoutSeconds, 1, 60));
        using var client = httpClientFactory.CreateClient(HttpClientName);
        client.Timeout = timeout;

        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client
            .PostAsync(opts.WebhookUrl.Trim(), content, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            logger?.LogWarning(
                "Form webhook returned {Status} for {Slug} {SubmissionId}",
                (int)response.StatusCode,
                definition.Slug,
                submission.Id);
        }
    }

    private Task SendEmailAsync(
        ZestFormsNotifyOptions opts,
        FormDefinitionDocument definition,
        FormSubmissionDocument submission,
        CancellationToken cancellationToken)
    {
        var email = opts.Email;
        if (!email.Enabled)
            return Task.CompletedTask;

        var recipients = (email.To ?? [])
            .SelectMany(t => t.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (recipients.Count == 0 || string.IsNullOrWhiteSpace(email.SmtpHost) || string.IsNullOrWhiteSpace(email.From))
        {
            logger?.LogDebug("Form email notify skipped — To/SmtpHost/From eksik ({Slug})", definition.Slug);
            return Task.CompletedTask;
        }

        cancellationToken.ThrowIfCancellationRequested();

        var body = new StringBuilder();
        body.Append("Yeni form gönderimi\n\n");
        body.Append("Form: ").Append(definition.Name).Append(" (").Append(definition.Slug).Append(")\n");
        body.Append("Id: ").Append(submission.Id).Append('\n');
        body.Append("Zaman (UTC): ").Append(submission.SubmittedAtUtc.UtcDateTime.ToString("o")).Append("\n\n");
        foreach (var pair in submission.Values.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
            body.Append(pair.Key).Append(": ").Append(pair.Value).Append('\n');

        using var message = new MailMessage
        {
            From = new MailAddress(email.From.Trim()),
            Subject = $"[Zest] Form: {definition.Name}",
            Body = body.ToString(),
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };
        foreach (var to in recipients)
            message.To.Add(to);

        using var client = new SmtpClient(email.SmtpHost.Trim(), email.SmtpPort)
        {
            EnableSsl = email.UseSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        if (!string.IsNullOrWhiteSpace(email.SmtpUser))
        {
            client.Credentials = new NetworkCredential(
                email.SmtpUser.Trim(),
                email.SmtpPassword ?? string.Empty);
        }

        // SmtpClient.SendAsync yok (net sync); Task.Run ile iptal duyarlı değil — kısa SMTP.
        client.Send(message);
        return Task.CompletedTask;
    }
}
