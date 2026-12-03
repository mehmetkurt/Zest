import type { CanvasPatternDefinition } from "./types";

/**
 * Editör içi blueprint’ler — recipe stub’larından türetilmiş; kör auto-apply yok.
 * hero+tiles · katalog+CTA · FAQ+quote
 */
export const CANVAS_PATTERNS: CanvasPatternDefinition[] = [
  {
    id: "hero-tiles",
    label: "Hero + kategoriler",
    description: "Hero slideshow + category-tiles satırı",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "hero-slideshow",
                config: {
                  eyebrow: "Zest",
                  headline: "Modüler CMS ile katalog ve teklif",
                  support:
                    "Canvas-first sayfalar — kalıp ile hızlı iskelet, sonra düzenleyin.",
                  ctaPrimaryLabel: "Teklif Al",
                  ctaPrimaryHref: "/teklif",
                  ctaSecondaryLabel: "Ürünleri Gör",
                  ctaSecondaryHref: "/urunler",
                  alt: "Hero görseli",
                },
              },
              {
                type: "category-tiles",
                config: { heading: "Kategoriler" },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "catalog-cta",
    label: "Katalog + CTA",
    description: "product-grid + teklif quote-form",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "product-grid",
                config: {
                  heading: "Öne çıkan ürünler",
                  lead: "Seçili ürünler — tüm katalog için Tümü’ne gidin.",
                },
              },
            ],
          },
        ],
      },
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "quote-form",
                config: {
                  heading: "Teklif Al",
                  lead: "İhtiyacınızı yazın; ekibimiz dönüş yapsın.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "faq-quote",
    label: "SSS + teklif",
    description: "faq + quote-form satırı",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "faq",
                config: {
                  heading: "Sıkça sorulan sorular",
                  lead: "Sevkiyat, özel ölçü üretim ve yerinde montaj hakkında.",
                },
              },
              {
                type: "quote-form",
                config: {
                  heading: "Teklif Al",
                  lead: "Sorunuz cevapsız mı kaldı? Formu doldurun.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
];

export function getCanvasPattern(id: string): CanvasPatternDefinition | undefined {
  return CANVAS_PATTERNS.find((p) => p.id === id);
}
