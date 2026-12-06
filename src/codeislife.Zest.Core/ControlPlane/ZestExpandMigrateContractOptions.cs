namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Expand–Migrate–Contract politika (ZD-EMC). Yapılandırma: <c>Zest:Schema</c>.
/// </summary>
public sealed class ZestExpandMigrateContractOptions
{
    public const string SectionName = "Zest:Schema";

    /// <summary>
    /// <see cref="ZestSchemaPhase.Contract"/> preflight’ına izin ver.
    /// Varsayılan <c>false</c> — Contract kör tetiklenmez (ZD §7.1).
    /// </summary>
    public bool AllowContract { get; set; }

    /// <summary>
    /// Operatör checklist: eski slot drain + rollback penceresi kapandı.
    /// Contract için <see cref="AllowContract"/> ile birlikte gerekir.
    /// </summary>
    public bool RollbackWindowClosed { get; set; }

    /// <summary>
    /// Operatör checklist: eski process trafik dışı (proxy cutover tamam).
    /// </summary>
    public bool OldSlotDrained { get; set; }
}
