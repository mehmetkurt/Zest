using System.Text.Json;
using codeislife.Zest.Core.Canvas;
using Microsoft.AspNetCore.SignalR;

namespace codeislife.Zest.Web.Admin.Hubs;

/// <summary>
/// Canvas draft preview hub (Piranha ruhu) — Admin editor ↔ preview viewport senkronu.
/// İmzalı kısa ömürlü draft token zorunlu; süresi dolmuş / geçersiz token reddedilir.
/// Marketplace / widget paketi yok; yalnızca Row/Cell/Widget draft JSON. Save ≠ Publish.
/// </summary>
public sealed class PreviewHub : Hub
{
    public const string DraftUpdatedEvent = "DraftUpdated";
    public const string PongEvent = "Pong";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly IPreviewSessionStore _sessions;
    private readonly IPreviewDraftTokenService _tokens;

    public PreviewHub(IPreviewSessionStore sessions, IPreviewDraftTokenService tokens)
    {
        _sessions = sessions;
        _tokens = tokens;
    }

    /// <summary>Draft token grubuna katıl (<c>editor</c> veya <c>preview</c>).</summary>
    public async Task JoinPreviewAsync(string draftToken, string role)
    {
        RequireValidToken(draftToken);
        var normalizedRole = NormalizeRole(role);
        await Groups.AddToGroupAsync(Context.ConnectionId, PreviewHubGroups.ForToken(draftToken));

        if (normalizedRole == "preview" && _sessions.TryGet(draftToken, out var latest) && latest is not null)
        {
            await Clients.Caller.SendAsync(DraftUpdatedEvent, latest);
        }
    }

    /// <summary>Draft token grubundan ayrıl.</summary>
    public Task LeavePreviewAsync(string draftToken)
    {
        // Ayrılma için imza zorunlu değil; boş token yine reddedilir.
        ArgumentException.ThrowIfNullOrWhiteSpace(draftToken);
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, PreviewHubGroups.ForToken(draftToken));
    }

    /// <summary>
    /// Editor draft gövdesini gruba yayınlar. Save/Publish değildir — yalnızca preview senkronu.
    /// </summary>
    public async Task PushDraftAsync(string draftToken, string pageId, string rowsJson)
    {
        var payload = RequireValidToken(draftToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(pageId);
        ArgumentNullException.ThrowIfNull(rowsJson);

        if (!string.Equals(payload.PageId, pageId.Trim(), StringComparison.Ordinal))
        {
            throw new HubException("Preview token sayfa kimliği ile eşleşmiyor.");
        }

        List<CanvasRow> rows;
        try
        {
            rows = JsonSerializer.Deserialize<List<CanvasRow>>(rowsJson, JsonOptions) ?? [];
        }
        catch (JsonException ex)
        {
            throw new HubException($"Draft JSON geçersiz: {ex.Message}");
        }

        var snapshot = new PreviewDraftSnapshot
        {
            DraftToken = draftToken,
            PageId = pageId,
            Rows = rows,
            UpdatedAtUtc = DateTimeOffset.UtcNow,
            ConnectionId = Context.ConnectionId
        };

        _sessions.Set(snapshot);
        await Clients.OthersInGroup(PreviewHubGroups.ForToken(draftToken)).SendAsync(DraftUpdatedEvent, snapshot);
    }

    /// <summary>Bağlantı sağlık kontrolü — geçerli token gerekir.</summary>
    public Task PingAsync(string draftToken)
    {
        RequireValidToken(draftToken);
        return Clients.Caller.SendAsync(PongEvent, draftToken, DateTimeOffset.UtcNow);
    }

    private PreviewTokenPayload RequireValidToken(string draftToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(draftToken);
        if (!_tokens.TryValidate(draftToken, out var payload) || payload is null)
        {
            throw new HubException("Preview token geçersiz veya süresi dolmuş.");
        }

        return payload;
    }

    private static string NormalizeRole(string? role)
    {
        if (string.Equals(role, "editor", StringComparison.OrdinalIgnoreCase))
        {
            return "editor";
        }

        if (string.Equals(role, "preview", StringComparison.OrdinalIgnoreCase))
        {
            return "preview";
        }

        throw new HubException("role 'editor' veya 'preview' olmalı.");
    }
}
