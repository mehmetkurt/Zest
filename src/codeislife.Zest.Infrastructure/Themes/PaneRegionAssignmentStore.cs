using System.Net;
using System.Text;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Domain.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Global pane/region assignment — Content zone hariç; widget strategy ile HTML üretir.
/// Canvas birincil kalır; theme marketplace yok.
/// </summary>
public sealed class PaneRegionAssignmentStore(
    IPaneAssignmentRepository repository,
    IZestThemeRegistry themes,
    IWidgetStrategyRegistry widgets) : IPaneRegionAssignmentStore
{
    public async Task<IReadOnlyList<PaneAssignmentDocument>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var items = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        return items.Select(ToDocument).ToList();
    }

    public async Task<IReadOnlyList<PaneAssignmentDocument>> ListByZoneAsync(
        string zoneId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneId);
        var items = await repository.ListByZoneAsync(zoneId.Trim(), cancellationToken)
            .ConfigureAwait(false);
        return items.Select(ToDocument).ToList();
    }

    public async Task<PaneAssignmentDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return item is null ? null : ToDocument(item);
    }

    public async Task<PaneAssignmentDocument> AssignAsync(
        PaneAssignmentInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.ZoneId);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.WidgetType);

        var theme = themes.GetActiveTheme();
        var zone = ResolveAssignableZone(theme, input.ZoneId);
        var strategy = EnsureWidgetRegistered(input.WidgetType);
        if (!ZestWidgetPlacement.AllowsArea(strategy.Manifest, zone.Role))
        {
            throw new InvalidOperationException(
                ZestWidgetPlacement.DescribeDenial(
                    strategy.Manifest,
                    $"area '{ZestWidgetPlacement.AreaName(zone.Role)}' (zone {zone.Id}) izinli değil."));
        }

        var assignment = PaneAssignment.Create(
            zoneId: zone.Id,
            widgetType: input.WidgetType.Trim(),
            configJson: input.ConfigJson,
            sortOrder: input.SortOrder);

        await repository.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        return ToDocument(assignment);
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await repository.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyDictionary<string, string>> RenderAssignedZonesAsync(
        IZestTheme theme,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(theme);

        var all = await repository.ListAsync(cancellationToken).ConfigureAwait(false);
        var assignableIds = theme.Manifest.Zones
            .Where(z => z.Role != ZestThemeZoneRole.Content)
            .Select(z => z.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var group in all
                     .Where(a => assignableIds.Contains(a.ZoneId))
                     .GroupBy(a => a.ZoneId, StringComparer.OrdinalIgnoreCase))
        {
            var zone = theme.Manifest.Zones.First(z =>
                string.Equals(z.Id, group.Key, StringComparison.OrdinalIgnoreCase));
            var ordered = group
                .OrderBy(a => a.SortOrder)
                .ThenBy(a => a.CreatedAtUtc)
                .ToList();
            map[zone.Id] = RenderZoneWidgets(zone, ordered);
        }

        return map;
    }

    private static ZestThemeZone ResolveAssignableZone(IZestTheme theme, string zoneId)
    {
        var zone = theme.Manifest.Zones.FirstOrDefault(z =>
            string.Equals(z.Id, zoneId.Trim(), StringComparison.OrdinalIgnoreCase));

        if (zone is null)
        {
            throw new InvalidOperationException(
                $"Tema zone '{zoneId}' bulunamadı (aktif: {theme.Manifest.Id}).");
        }

        if (zone.Role == ZestThemeZoneRole.Content)
        {
            throw new InvalidOperationException(
                "Content zone canvas birincildir — pane assignment kabul etmez.");
        }

        return zone;
    }

    private IWidgetRenderingStrategy EnsureWidgetRegistered(string widgetType)
    {
        var strategy = widgets.GetStrategy(widgetType);
        if (strategy is null)
        {
            throw new InvalidOperationException(
                $"Widget tipi kayıtlı değil: '{widgetType}'. Marketplace yok.");
        }

        return strategy;
    }

    private string RenderZoneWidgets(ZestThemeZone zone, IReadOnlyList<PaneAssignment> assignments)
    {
        var sb = new StringBuilder();
        var isFloatingContact = string.Equals(
            zone.Id,
            "FloatingContact",
            StringComparison.OrdinalIgnoreCase);

        var roleClass = zone.Role switch
        {
            ZestThemeZoneRole.Header => "zest-site-header",
            ZestThemeZoneRole.Footer => "zest-site-footer",
            _ when isFloatingContact => "zest-pane zest-floating-contact",
            _ => "zest-pane"
        };

        sb.Append("<div class=\"")
            .Append(roleClass)
            .Append("\" data-pane-id=\"")
            .Append(Encode(zone.Id))
            .Append("\" data-pane-assigned=\"true\"");
        if (isFloatingContact)
        {
            sb.Append(" data-floating-contact=\"true\" role=\"navigation\" aria-label=\"Hızlı iletişim\"");
        }

        sb.Append(">\n");

        // FloatingContact: tel+WA chrome korunur; pane seed ek içerik olarak gelir.
        if (isFloatingContact)
        {
            sb.Append(
                """
                  <a class="zest-floating-contact__slot zest-floating-contact__slot--tel" href="tel:" aria-label="Telefon ile ara" title="Telefon ile ara">Ara</a>
                  <a class="zest-floating-contact__slot zest-floating-contact__slot--wa" href="https://wa.me/" aria-label="WhatsApp ile yaz" title="WhatsApp ile yaz" rel="noopener noreferrer" target="_blank">WhatsApp</a>

                """);
        }

        foreach (var assignment in assignments)
        {
            sb.Append("  <div class=\"zest-pane-widget\" data-assignment-id=\"")
                .Append(Encode(assignment.Id.ToString("D")))
                .Append("\" data-widget-type=\"")
                .Append(Encode(assignment.WidgetType))
                .Append("\">\n");

            var strategy = widgets.GetStrategy(assignment.WidgetType);
            if (strategy is null)
            {
                sb.Append("    <p class=\"zest-widget-unknown\">Bilinmeyen widget: ")
                    .Append(Encode(assignment.WidgetType))
                    .Append("</p>\n");
            }
            else if (!ZestWidgetPlacement.AllowsArea(strategy.Manifest, zone.Role))
            {
                sb.Append("    <p class=\"zest-widget-placement\" data-placement=\"area\">Placement yasak (")
                    .Append(Encode(ZestWidgetPlacement.AreaName(zone.Role)))
                    .Append("): ")
                    .Append(Encode(assignment.WidgetType))
                    .Append("</p>\n");
            }
            else
            {
                sb.Append(strategy.RenderHtml(assignment.ConfigJson));
            }

            sb.Append("  </div>\n");
        }

        sb.Append("</div>\n");
        return sb.ToString();
    }

    private static PaneAssignmentDocument ToDocument(PaneAssignment assignment) => new()
    {
        Id = assignment.Id,
        ZoneId = assignment.ZoneId,
        WidgetType = assignment.WidgetType,
        ConfigJson = assignment.ConfigJson,
        SortOrder = assignment.SortOrder,
        CreatedAtUtc = assignment.CreatedAtUtc,
        UpdatedAtUtc = assignment.UpdatedAtUtc
    };

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
