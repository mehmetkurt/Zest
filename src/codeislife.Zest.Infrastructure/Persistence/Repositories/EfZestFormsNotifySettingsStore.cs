using System.Text.Json;
using System.Text.Json.Serialization;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Infrastructure.Persistence.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Persistence.Repositories;

/// <summary>
/// SQLite Forms Notify overlay — Admin kaydet → runtime oku (restart-free).
/// </summary>
public sealed class EfZestFormsNotifySettingsStore(
    IDbContextFactory<ZestDbContext> dbFactory,
    ILogger<EfZestFormsNotifySettingsStore>? logger = null) : IZestFormsNotifySettingsStore
{
    public const int SingletonId = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public ZestFormsNotifyOptions? GetOverlay()
    {
        try
        {
            using var db = dbFactory.CreateDbContext();
            var record = db.FormsNotifySettings
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == SingletonId);
            if (record is null || string.IsNullOrWhiteSpace(record.DocumentJson))
                return null;

            return JsonSerializer.Deserialize<ZestFormsNotifyOptions>(record.DocumentJson, JsonOptions);
        }
        catch (Exception ex) when (IsSchemaNotReady(ex))
        {
            logger?.LogDebug(ex, "FormsNotifySettings henüz yok; appsettings baseline.");
            return null;
        }
    }

    public void SaveOverlay(ZestFormsNotifyOptions overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        var json = JsonSerializer.Serialize(overlay, JsonOptions);

        try
        {
            using var db = dbFactory.CreateDbContext();
            var record = db.FormsNotifySettings.FirstOrDefault(r => r.Id == SingletonId);
            if (record is null)
            {
                db.FormsNotifySettings.Add(new FormsNotifySettingsRecord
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
            logger?.LogDebug(ex, "FormsNotifySettings henüz yok; Save atlandı (migrate sonrası).");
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
