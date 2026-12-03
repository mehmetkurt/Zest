using Microsoft.AspNetCore.SignalR;

namespace codeislife.Zest.Web.Admin.Hubs;

/// <summary>
/// Canvas preview hub stub (Piranha ruhu) — gerçek viewport senkronu sonraki faz.
/// </summary>
public sealed class PreviewHub : Hub
{
    public Task PingAsync(string draftToken)
        => Clients.Caller.SendAsync("Pong", draftToken, DateTimeOffset.UtcNow);
}
