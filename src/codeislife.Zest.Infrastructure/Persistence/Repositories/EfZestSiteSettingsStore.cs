using System.Text.Json;
using System.Text.Json.Serialization;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Infrastructure.Persistence.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

/// <summary>
/// SQLite site settings overlay — Admin kaydet → Public oku (restart-free).
/// </summary>
public sealed class EfZestSiteSettingsStore(
    IDbContextFactory<ZestDbContext> dbFactory,
    ILogger<EfZestSiteSettingsStore>? logger = null) : IZestSiteSettingsStore
{
    public const int SingletonId = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public ZestSiteSettingsOverlay? GetOverlay()
    {
        try
        {
            using var db = dbFactory.CreateDbContext();
            var record = db.SiteSettings
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == SingletonId);
            if (record is null || string.IsNullOrWhiteSpace(record.DocumentJson))
                return null;

            return JsonSerializer.Deserialize<ZestSiteSettingsOverlay>(record.DocumentJson, JsonOptions);
        }
        catch (Exception ex) when (IsSchemaNotReady(ex))
        {
            logger?.LogDebug(ex, "SiteSettings henüz yok; gömülü defaults.");
            return null;
        }
    }

    public void SaveOverlay(ZestSiteSettingsOverlay overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        var json = JsonSerializer.Serialize(overlay, JsonOptions);

        try
        {
            using var db = dbFactory.CreateDbContext();
            var record = db.SiteSettings.FirstOrDefault(r => r.Id == SingletonId);
            if (record is null)
            {
                db.SiteSettings.Add(new SiteSettingsRecord
                {
                    Id = SingletonId,
                    DocumentJson = json,
                    UpdatedAtUtc = DateTimeOffset.UtcNow
                });
            }
            else
            {
                record.DocumentJson = json;
                record.UpdatedAtUtc = DateTimeOffset.UtcNow;
            }

            db.SaveChanges();
        }
        catch (Exception ex) when (IsSchemaNotReady(ex))
        {
            logger?.LogDebug(ex, "SiteSettings henüz yok; Save atlandı (migrate sonrası).");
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
