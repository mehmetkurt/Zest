using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Configuration;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary><see cref="IZestPersistenceRegistrar.Register"/> için çözümlenmiş bağlantı + options.</summary>
public sealed class ZestPersistenceRegistrationContext
{
    public required ZestPersistenceOptions Options { get; init; }

    /// <summary>Çözümlenmiş connection string (override veya config).</summary>
    public required string ConnectionString { get; init; }

    public IConfiguration? Configuration { get; init; }
}
