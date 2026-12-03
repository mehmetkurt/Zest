using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>Process-local single-flight kilidi.</summary>
public sealed class InMemoryUpdateLock : IUpdateLock
{
    private readonly object _gate = new();
    private string? _owner;

    public Task<bool> TryAcquireAsync(string owner, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            if (_owner is not null && !_owner.Equals(owner, StringComparison.Ordinal))
                return Task.FromResult(false);

            _owner = owner;
            return Task.FromResult(true);
        }
    }

    public Task ReleaseAsync(string owner, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        lock (_gate)
        {
            if (_owner is not null && _owner.Equals(owner, StringComparison.Ordinal))
                _owner = null;
        }

        return Task.CompletedTask;
    }

    public Task<bool> IsHeldAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            return Task.FromResult(_owner is not null);
        }
    }

    public Task<string?> GetOwnerAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            return Task.FromResult(_owner);
        }
    }
}
