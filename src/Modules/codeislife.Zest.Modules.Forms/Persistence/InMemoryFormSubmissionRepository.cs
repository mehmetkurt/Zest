using System.Collections.Concurrent;
using codeislife.Zest.Domain.Forms;

namespace codeislife.Zest.Modules.Forms.Persistence;

/// <summary>In-memory FormSubmission store — EF sonraki faz.</summary>
public sealed class InMemoryFormSubmissionRepository : IFormSubmissionRepository
{
    private readonly ConcurrentDictionary<Guid, FormSubmission> _submissions = new();

    public Task<FormSubmission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _submissions.TryGetValue(id, out var submission);
        return Task.FromResult(submission);
    }

    public Task<IReadOnlyList<FormSubmission>> ListByFormIdAsync(
        Guid formId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<FormSubmission> list = _submissions.Values
            .Where(s => s.FormId == formId)
            .OrderByDescending(s => s.SubmittedAtUtc)
            .ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(FormSubmission submission, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(submission);
        if (!_submissions.TryAdd(submission.Id, submission))
            throw new InvalidOperationException($"Form submission '{submission.Id}' already exists.");
        return Task.CompletedTask;
    }

    public Task DeleteByFormIdAsync(Guid formId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        foreach (var id in _submissions.Where(kv => kv.Value.FormId == formId).Select(kv => kv.Key).ToList())
            _submissions.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
