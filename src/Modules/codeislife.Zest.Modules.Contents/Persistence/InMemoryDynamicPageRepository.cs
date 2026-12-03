using System.Collections.Concurrent;
using codeislife.Zest.Domain.Contents;

namespace codeislife.Zest.Modules.Contents.Persistence;

/// <summary>In-memory DynamicPage store — EF sonraki faz.</summary>
public sealed class InMemoryDynamicPageRepository : IDynamicPageRepository
{
    private readonly ConcurrentDictionary<Guid, DynamicPage> _pages = new();
    private int _seedGate;

    public async Task EnsureSeedAsync(CancellationToken cancellationToken = default)
    {
        if (Interlocked.Exchange(ref _seedGate, 1) == 1)
            return;

        await ContentsSeed.EnsureAsync(this, cancellationToken).ConfigureAwait(false);
    }

    public Task<DynamicPage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _pages.TryGetValue(id, out var page);
        return Task.FromResult(page);
    }

    public Task<DynamicPage?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var normalized = slug.Trim().ToLowerInvariant().Replace(' ', '-');
        var page = _pages.Values.FirstOrDefault(p =>
            string.Equals(p.Slug, normalized, StringComparison.Ordinal));
        return Task.FromResult(page);
    }

    public Task<IReadOnlyList<DynamicPage>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<DynamicPage> list = _pages.Values.OrderBy(p => p.Title).ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(DynamicPage page, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_pages.TryAdd(page.Id, page))
            throw new InvalidOperationException($"Page '{page.Id}' already exists.");
        return Task.CompletedTask;
    }

    public Task UpdateAsync(DynamicPage page, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _pages[page.Id] = page;
        return Task.CompletedTask;
    }
}
