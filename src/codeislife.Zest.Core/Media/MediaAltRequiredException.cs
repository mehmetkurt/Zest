namespace codeislife.Zest.Core.Media;

/// <summary>
/// <c>Zest:Media:RequireAlt=true</c> iken görsel alt metni eksik — upload reddedilir.
/// </summary>
public sealed class MediaAltRequiredException : InvalidOperationException
{
    public MediaAltRequiredException()
        : base(MediaAltRules.MissingAltRequiredMessage)
    {
    }

    public MediaAltRequiredException(string message)
        : base(message)
    {
    }
}
