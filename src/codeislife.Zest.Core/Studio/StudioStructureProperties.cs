using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Core.Studio;

/// <summary>Row / Cell / Area ortak yapı özellikleri (widget manifest dışı).</summary>
public static class StudioStructureProperties
{
    public static IReadOnlyList<StudioPropertyFieldDocument> ForRow() =>
    [
        new()
        {
            Key = "gap",
            Label = "Boşluk",
            Kind = ZestWidgetFieldKind.Select,
            Group = "Düzen",
            Options =
            [
                new() { Value = "none", Label = "Yok" },
                new() { Value = "sm", Label = "Küçük" },
                new() { Value = "md", Label = "Orta" },
                new() { Value = "lg", Label = "Büyük" }
            ]
        },
        new()
        {
            Key = "padding",
            Label = "İç boşluk",
            Kind = ZestWidgetFieldKind.Select,
            Group = "Stil",
            Options =
            [
                new() { Value = "none", Label = "Yok" },
                new() { Value = "sm", Label = "Küçük" },
                new() { Value = "md", Label = "Orta" },
                new() { Value = "lg", Label = "Büyük" }
            ]
        },
        new()
        {
            Key = "background",
            Label = "Arka plan",
            Kind = ZestWidgetFieldKind.Color,
            Group = "Stil",
            Hint = "Boş = şeffaf (board zemini)",
            ResetLabel = "Şeffaf"
        },
        new()
        {
            Key = "align",
            Label = "Hizalama",
            Kind = ZestWidgetFieldKind.Align,
            Group = "Stil"
        },
        new()
        {
            Key = "visibility",
            Label = "Görünürlük",
            Kind = ZestWidgetFieldKind.Select,
            Group = "Düzen",
            Options =
            [
                new() { Value = "visible", Label = "Görünür" },
                new() { Value = "hidden", Label = "Gizli" }
            ]
        }
    ];

    public static IReadOnlyList<StudioPropertyFieldDocument> ForCell() =>
    [
        new()
        {
            Key = "span",
            Label = "Genişlik (span)",
            Kind = ZestWidgetFieldKind.Number,
            Group = "Düzen",
            Hint = "1–12 grid birimi"
        },
        new()
        {
            Key = "align",
            Label = "Hizalama",
            Kind = ZestWidgetFieldKind.Align,
            Group = "Stil"
        }
    ];

    public static IReadOnlyList<StudioPropertyFieldDocument> ForArea(string areaName) =>
    [
        new()
        {
            Key = "area",
            Label = "Bölge",
            Kind = ZestWidgetFieldKind.Text,
            Group = "Area",
            Hint = areaName
        }
    ];
}
