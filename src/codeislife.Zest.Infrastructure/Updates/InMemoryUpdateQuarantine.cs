using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

public sealed class InMemoryUpdateQuarantine : IUpdateQuarantine
{
    private readonly object _gate = new();
    private UpdateQuarantineEntry? _current;

    public Task QuarantineAsync(string reason, UpdatePipelineResult result, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentNullException.ThrowIfNull(result);
        lock (_gate)
        {
            _current = new UpdateQuarantineEntry(reason, DateTimeOffset.UtcNow, result);
        }

        return Task.CompletedTask;
    }

    public Task<UpdateQuarantineEntry?> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            return Task.FromResult(_current);
        }
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            _current = null;
        }

        return Task.CompletedTask;
    }
}
