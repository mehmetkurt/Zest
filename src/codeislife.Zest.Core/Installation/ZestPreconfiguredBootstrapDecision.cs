namespace codeislife.Zest.Core.Installation;

/// <summary>Preconfigured bootstrap sonucu.</summary>
public enum ZestPreconfiguredBootstrapAction
{
    /// <summary>Yazma yok (Interactive veya zaten completed).</summary>
    None = 0,

    /// <summary>Marker <c>completed</c> yaz.</summary>
    WriteCompleted = 1,

    /// <summary>Çelişki / geçersiz config — fail-fast.</summary>
    Fail = 2
}

/// <summary>
/// Preconfigured bootstrap karar modeli (saf; I/O yok).
/// Kanıt: Mode=Preconfigured · marker completed · env <see cref="ZestInstallationEnv.Completed"/>.
/// </summary>
public sealed class ZestPreconfiguredBootstrapDecision
{
    public required ZestPreconfiguredBootstrapAction Action { get; init; }
    public string? Error { get; init; }

    public static ZestPreconfiguredBootstrapDecision None()
        => new() { Action = ZestPreconfiguredBootstrapAction.None };

    public static ZestPreconfiguredBootstrapDecision Write()
        => new() { Action = ZestPreconfiguredBootstrapAction.WriteCompleted };

    public static ZestPreconfiguredBootstrapDecision Fail(string error)
        => new() { Action = ZestPreconfiguredBootstrapAction.Fail, Error = error };
}

/// <summary>
/// Preconfigured bootstrap kuralları — unit-test edilebilir.
/// </summary>
public static class ZestPreconfiguredBootstrapEvaluator
{
    /// <summary>
    /// Marker yoksa / incomplete ise Mode veya env ile completed yazar.
    /// Mode=Preconfigured + geçersiz Provider/CS → Fail.
    /// pending-restart marker + Preconfigured/env → Fail (çelişki).
    /// </summary>
    public static ZestPreconfiguredBootstrapDecision Evaluate(
        ZestInstallationMode mode,
        bool envCompleted,
        ZestInstallationMarker? existing,
        bool hasValidPersistenceConfig)
    {
        if (existing?.IsCompleted == true)
            return ZestPreconfiguredBootstrapDecision.None();

        var wantsPreconfiguredPath =
            mode == ZestInstallationMode.Preconfigured || envCompleted;

        if (!wantsPreconfiguredPath)
            return ZestPreconfiguredBootstrapDecision.None();

        if (existing is not null
            && string.Equals(existing.Status, "pending-restart", StringComparison.OrdinalIgnoreCase))
        {
            return ZestPreconfiguredBootstrapDecision.Fail(
                "Zest installation çelişkisi: marker status=pending-restart iken " +
                "Mode=Preconfigured veya ZEST_INSTALLATION_COMPLETED aktif. " +
                "Wizard restart tamamlanmadan preconfigured bootstrap çalışmaz.");
        }

        if (!hasValidPersistenceConfig)
        {
            return ZestPreconfiguredBootstrapDecision.Fail(
                "Zest installation Preconfigured: geçerli Zest:Persistence:Provider + " +
                "ConnectionStrings (Sqlite dışı zorunlu) gerekli. " +
                "Mode=Preconfigured veya ZEST_INSTALLATION_COMPLETED=1 iken CS eksik/geçersiz.");
        }

        return ZestPreconfiguredBootstrapDecision.Write();
    }
}
