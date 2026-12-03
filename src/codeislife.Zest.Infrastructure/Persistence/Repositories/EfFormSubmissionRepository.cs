using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

public sealed class EfFormSubmissionRepository(IDbContextFactory<ZestDbContext> dbFactory)
    : IFormSubmissionRepository
{
    public async Task<FormSubmission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.FormSubmissions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            .ConfigureAwait(false);
        return record is null ? null : PersistenceMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<FormSubmission>> ListByFormIdAsync(
        Guid formId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.FormSubmissions
            .AsNoTracking()
            .Where(s => s.FormId == formId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        // SQLite: DateTimeOffset ORDER BY desteklenmez — istemci tarafı sıralama
        return records
            .OrderByDescending(s => s.SubmittedAtUtc)
            .Select(PersistenceMapper.ToDomain)
            .ToList();
    }

    public async Task AddAsync(FormSubmission submission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(submission);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (await db.FormSubmissions.AnyAsync(s => s.Id == submission.Id, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException($"Form submission '{submission.Id}' already exists.");

        db.FormSubmissions.Add(PersistenceMapper.ToRecord(submission));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteByFormIdAsync(Guid formId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await db.FormSubmissions
            .Where(s => s.FormId == formId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        if (rows.Count == 0)
            return;

        db.FormSubmissions.RemoveRange(rows);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
