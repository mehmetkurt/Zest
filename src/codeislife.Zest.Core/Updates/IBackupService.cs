namespace codeislife.Zest.Core.Updates;

/// <summary>Yedek parçası — DB, blob veya içerik export.</summary>
public sealed record BackupArtifact(string Kind, string Location, long? SizeBytes = null);

/// <summary>
/// Yedekleme sonucu. Başarılı yedekte Location kök kimliktir;
/// Artifacts en az db + blob + content içermelidir (yalnızca SQL yetmez).
/// </summary>
public sealed record BackupResult(
    bool Succeeded,
    string? Location,
    IReadOnlyList<BackupArtifact> Artifacts,
    string? Error);

/// <summary>
/// Yedekleme: DB + blob + içerik export (yalnızca SQL yetmez).
/// Host: dosya tabanlı (<c>DiskBackupService</c>); stub/test: in-memory.
/// </summary>
public interface IBackupService
{
    Task<BackupResult> CreateBackupAsync(CancellationToken cancellationToken = default);

    /// <summary>Önceki yedekten geri yükleme (failure / quarantine yolu).</summary>
    Task<BackupResult> RestoreAsync(string location, CancellationToken cancellationToken = default);
}
