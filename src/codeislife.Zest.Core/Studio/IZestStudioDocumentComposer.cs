namespace codeislife.Zest.Core.Studio;

/// <summary>
/// Draft canvas’tan <see cref="StudioPageDocument"/> üretir — kalıcılık şeması uydurmaz.
/// </summary>
public interface IZestStudioDocumentComposer
{
    Task<StudioPageDocument?> ComposeAsync(
        Guid pageId,
        CancellationToken cancellationToken = default);
}
