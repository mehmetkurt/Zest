namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// Draft token başına son PreviewHub anlık görüntüsü (geç katılan preview istemcileri için).
/// </summary>
public interface IPreviewSessionStore
{
    void Set(PreviewDraftSnapshot snapshot);
    bool TryGet(string draftToken, out PreviewDraftSnapshot? snapshot);
    void Remove(string draftToken);
}
