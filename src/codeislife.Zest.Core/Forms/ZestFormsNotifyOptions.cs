namespace codeislife.Zest.Core.Forms;

/// <summary>
/// Form submit outbound bildirimi — <c>Zest:Forms:Notify</c>.
/// Inbox kalır; başarısız notify submit’i bozmaz.
/// </summary>
public sealed class ZestFormsNotifyOptions
{
    public const string SectionName = "Zest:Forms:Notify";

    /// <summary>Genel anahtar — kapalıysa webhook/e-posta atlanır.</summary>
    public bool Enabled { get; set; }

    /// <summary>HTTP POST JSON webhook URL; boşsa webhook yok.</summary>
    public string? WebhookUrl { get; set; }

    public int WebhookTimeoutSeconds { get; set; } = 5;

    public ZestFormsNotifyEmailOptions Email { get; set; } = new();

    /// <summary>Derin kopya — Admin form / store mutasyonu options singleton’ını bozmasın.</summary>
    public ZestFormsNotifyOptions Clone() => new()
    {
        Enabled = Enabled,
        WebhookUrl = WebhookUrl,
        WebhookTimeoutSeconds = WebhookTimeoutSeconds,
        Email = Email.Clone()
    };
}

/// <summary>SMTP e-posta bildirimi (opsiyonel).</summary>
public sealed class ZestFormsNotifyEmailOptions
{
    public bool Enabled { get; set; }

    public string? From { get; set; }

    /// <summary>Alıcı listesi (virgül veya dizi config).</summary>
    public string[] To { get; set; } = [];

    public string? SmtpHost { get; set; }

    public int SmtpPort { get; set; } = 25;

    public bool UseSsl { get; set; }

    public string? SmtpUser { get; set; }

    public string? SmtpPassword { get; set; }

    public ZestFormsNotifyEmailOptions Clone() => new()
    {
        Enabled = Enabled,
        From = From,
        To = (To ?? []).ToArray(),
        SmtpHost = SmtpHost,
        SmtpPort = SmtpPort,
        UseSsl = UseSsl,
        SmtpUser = SmtpUser,
        SmtpPassword = SmtpPassword
    };
}
