namespace codeislife.Zest.Core.Updates;

/// <summary>Versioned şema migration (kod/paket güncellemesinden ayrı).</summary>
public interface ISchemaMigration
{
    string Id { get; }

    string Version { get; }

    Task UpAsync(CancellationToken cancellationToken = default);

    Task DownAsync(CancellationToken cancellationToken = default);
}
