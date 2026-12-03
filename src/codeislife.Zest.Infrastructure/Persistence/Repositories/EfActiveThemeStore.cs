using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Persistence.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

/// <summary>
/// SQLite aktif tema — Admin SetActive → Public GetActive (restart-free).
/// Migrate öncesi tablo yoksa soft-fail (registry bellek fallback).
/// </summary>
public sealed class EfActiveThemeStore(
    IDbContextFactory<ZestDbContext> dbFactory,
    ILogger<EfActiveThemeStore>? logger = null) : IActiveThemeStore
{
    public const int SingletonId = 1;

    public string? GetActiveThemeId()
    {
        try
        {
            using var db = dbFactory.CreateDbContext();
            var record = db.ActiveThemes
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == SingletonId);
            return string.IsNullOrWhiteSpace(record?.ThemeId) ? null : record.ThemeId.Trim();
        }
        catch (Exception ex) when (IsSchemaNotReady(ex))
        {
            logger?.LogDebug(ex, "ActiveThemes henüz yok; bellek fallback.");
            return null;
        }
    }

    public void SetActiveThemeId(string themeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(themeId);
        var normalized = themeId.Trim();

        try
        {
            using var db = dbFactory.CreateDbContext();
            var record = db.ActiveThemes.FirstOrDefault(r => r.Id == SingletonId);
            if (record is null)
            {
                db.ActiveThemes.Add(new ActiveThemeRecord
                {
                    Id = SingletonId,
                    ThemeId = normalized,
                    UpdatedAtUtc = DateTimeOffset.UtcNow
                });
            }
            else
            {
                record.ThemeId = normalized;
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
            }

            db.SaveChanges();
        }
        catch (Exception ex) when (IsSchemaNotReady(ex))
        {
            logger?.LogDebug(ex, "ActiveThemes henüz yok; SetActive bellek-only.");
        }
    }

    private static bool IsSchemaNotReady(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current is SqliteException sqlite &&
                (sqlite.SqliteErrorCode == 1 ||
                 sqlite.Message.Contains("no such table", StringComparison.OrdinalIgnoreCase)))
                return true;

            if (current.Message.Contains("no such table", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
