namespace codeislife.Zest.Core.Updates;

public sealed record UpdateQuarantineEntry(
    string Reason,
    DateTimeOffset QuarantinedAtUtc,
    UpdatePipelineResult LastResult);

/// <summary>Başarısız update sonrası yarım state’i işaretler; sessiz devam yok.</summary>
public interface IUpdateQuarantine
{
    Task QuarantineAsync(string reason, UpdatePipelineResult result, CancellationToken cancellationToken = default);

    Task<UpdateQuarantineEntry?> GetCurrentAsync(CancellationToken cancellationToken = default);

    Task ClearAsync(CancellationToken cancellationToken = default);
}
