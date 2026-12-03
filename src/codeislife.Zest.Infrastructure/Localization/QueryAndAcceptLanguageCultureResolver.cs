using codeislife.Zest.Core.Localization;

namespace codeislife.Zest.Infrastructure.Localization;

/// <summary>
/// Öncelik: explicit query → Accept-Language → site varsayılanı → katalog varsayılanı.
/// </summary>
public sealed class QueryAndAcceptLanguageCultureResolver : IZestCultureResolver
{
    private readonly IZestCultureCatalog _catalog;

    public QueryAndAcceptLanguageCultureResolver(IZestCultureCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public ZestCultureInfo Resolve(ZestCultureResolveRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var fromExplicit = _catalog.Find(request.ExplicitCulture);
        if (fromExplicit is not null)
            return fromExplicit;

        foreach (var candidate in ParseAcceptLanguage(request.AcceptLanguage))
        {
            var match = _catalog.Find(candidate);
            if (match is not null)
                return match;
        }

        var fromSite = _catalog.Find(request.SiteDefaultCultureName);
        if (fromSite is not null)
            return fromSite;

        return _catalog.DefaultCulture;
    }

    internal static IEnumerable<string> ParseAcceptLanguage(string? header)
    {
        if (string.IsNullOrWhiteSpace(header))
            yield break;

        // "tr-TR,tr;q=0.9,en-US;q=0.8" → q-weight sıralı
        var parts = header.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var ranked = new List<(string Tag, double Q)>(parts.Length);

        foreach (var part in parts)
        {
            var segments = part.Split(';', StringSplitOptions.TrimEntries);
            if (segments.Length == 0 || string.IsNullOrWhiteSpace(segments[0]))
                continue;

            var q = 1.0;
            for (var i = 1; i < segments.Length; i++)
            {
                var s = segments[i];
                if (s.StartsWith("q=", StringComparison.OrdinalIgnoreCase)
                    && double.TryParse(
                        s.AsSpan(2),
                        System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out var parsed))
                {
                    q = parsed;
                }
            }

            ranked.Add((segments[0], q));
        }

        foreach (var item in ranked.OrderByDescending(x => x.Q))
            yield return item.Tag;
    }
}
