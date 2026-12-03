using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>MVP baseline migration — gerçek EF/SQL sonraki faz.</summary>
public sealed class CoreBaselineMigration : ISchemaMigration
{
    public string Id => "core.001.baseline";
    public string Version => "0.1.0";

    public Task UpAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }

    public Task DownAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }
}

/// <summary>MVP update surface migration — ledger + backup sözleşmesi.</summary>
public sealed class CoreUpdateSurfaceMigration : ISchemaMigration
{
    public string Id => "core.002.update-surface";
    public string Version => "0.2.0";

    public Task UpAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }

    public Task DownAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }
}
