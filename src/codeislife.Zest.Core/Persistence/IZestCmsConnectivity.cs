namespace codeislife.Zest.Core.Persistence;

/// <summary>CMS store ping sonucu (CPH-R1).</summary>
public sealed record ZestCmsPingResult(bool Ok, string Provider, string? Message);

/// <summary>
/// CMS bağlantı ping — readiness DB check (EF CanConnect / Mongo ping).
/// </summary>
public interface IZestCmsConnectivity
{
    Task<ZestCmsPingResult> PingAsync(CancellationToken cancellationToken = default);
}
