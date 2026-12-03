using System.Collections.Concurrent;
using codeislife.Zest.Domain.Forms;

namespace codeislife.Zest.Modules.Forms.Persistence;

/// <summary>In-memory FormDefinition store — EF sonraki faz.</summary>
public sealed class InMemoryFormDefinitionRepository : IFormDefinitionRepository
{
    private readonly ConcurrentDictionary<Guid, FormDefinition> _definitions = new();

    public Task<FormDefinition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _definitions.TryGetValue(id, out var definition);
        return Task.FromResult(definition);
    }

    public Task<FormDefinition?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        var normalized = FormDefinition.NormalizeSlug(slug);
        var match = _definitions.Values.FirstOrDefault(d =>
            string.Equals(d.Slug, normalized, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(match);
    }

    public Task<IReadOnlyList<FormDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<FormDefinition> list = _definitions.Values
            .OrderByDescending(d => d.UpdatedAtUtc)
            .ThenBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(FormDefinition definition, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(definition);

        EnsureUniqueSlug(definition.Slug, exceptId: null);
        if (!_definitions.TryAdd(definition.Id, definition))
            throw new InvalidOperationException($"Form definition '{definition.Id}' already exists.");

        return Task.CompletedTask;
    }

    public Task UpdateAsync(FormDefinition definition, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(definition);

        if (!_definitions.ContainsKey(definition.Id))
            throw new InvalidOperationException($"Form definition '{definition.Id}' was not found.");

        EnsureUniqueSlug(definition.Slug, exceptId: definition.Id);
        _definitions[definition.Id] = definition;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _definitions.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    private void EnsureUniqueSlug(string slug, Guid? exceptId)
    {
        var clash = _definitions.Values.FirstOrDefault(d =>
            string.Equals(d.Slug, slug, StringComparison.OrdinalIgnoreCase)
            && (!exceptId.HasValue || d.Id != exceptId.Value));

        if (clash is not null)
            throw new InvalidOperationException($"Form slug '{slug}' already exists.");
    }
}
