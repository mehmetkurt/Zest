namespace codeislife.Zest.Core.Canvas;

/// <summary>PreviewHub SignalR grup adları.</summary>
public static class PreviewHubGroups
{
    public static string ForToken(string draftToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(draftToken);
        return $"preview:{draftToken}";
    }
}
