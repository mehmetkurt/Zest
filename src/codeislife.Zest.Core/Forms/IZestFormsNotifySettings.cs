namespace codeislife.Zest.Core.Forms;

/// <summary>
/// Effective Forms Notify — Admin overlay varsa o; yoksa appsettings baseline.
/// </summary>
public interface IZestFormsNotifySettings
{
    ZestFormsNotifyOptions GetEffective();
}
