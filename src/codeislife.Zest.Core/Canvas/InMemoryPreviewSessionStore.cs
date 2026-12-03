using System.Collections.Concurrent;

namespace codeislife.Zest.Core.Canvas;

/// <summary>In-memory PreviewHub draft oturumu — tek host süreci.</summary>
public sealed class InMemoryPreviewSessionStore : IPreviewSessionStore
{
    private readonly ConcurrentDictionary<string, PreviewDraftSnapshot> _sessions =
        new(StringComparer.Ordinal);

    public void Set(PreviewDraftSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(snapshot.DraftToken);
        _sessions[snapshot.DraftToken] = snapshot;
    }

    public bool TryGet(string draftToken, out PreviewDraftSnapshot? snapshot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(draftToken);
        if (_sessions.TryGetValue(draftToken, out var found))
        {
            snapshot = found;
            return true;
        }

        snapshot = null;
        return false;
    }

    public void Remove(string draftToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(draftToken);
        _sessions.TryRemove(draftToken, out _);
    }
}
