namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Global pane/region assignment kalıcılık + çözümleme.
/// Canvas Row/Cell/Widget birincil kalır; Content zone atanamaz. Theme marketplace yok.
/// </summary>
public interface IPaneRegionAssignmentStore
{
    Task<IReadOnlyList<PaneAssignmentDocument>> ListAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaneAssignmentDocument>> ListByZoneAsync(
        string zoneId,
        CancellationToken cancellationToken = default);

    Task<PaneAssignmentDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Zone'a widget atar. Zone aktif temada olmalı; rol Content olamaz;
    /// widget tipi strategy registry'de kayıtlı olmalı.
    /// </summary>
    Task<PaneAssignmentDocument> AssignAsync(
        PaneAssignmentInput input,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atanabilir zone'lar için HTML haritası (zoneId → HTML).
    /// Atama yoksa zone anahtarı dönmez (caller stub chrome kullanır).
    /// </summary>
    Task<IReadOnlyDictionary<string, string>> RenderAssignedZonesAsync(
        IZestTheme theme,
        CancellationToken cancellationToken = default);
}
