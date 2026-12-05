namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Kurulum sonrası process yeniden başlatma — overlay’in yüklenmesi için.
/// Önce yeni süreç spawn, sonra mevcut host stop.
/// </summary>
public interface IZestProcessRestarter
{
    /// <summary>
    /// Gecikmeli yeniden başlatma talep eder (HTTP yanıtı önce flush edilir).
    /// </summary>
    void RequestRestart(TimeSpan? delay = null);
}
