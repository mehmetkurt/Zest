import { registerCanvasPattern } from "./registry";
import type { CanvasPatternDefinition } from "./types";

/**
 * Editör builtin blueprint’ler — recipe stub’larından türetilmiş; kör auto-apply yok.
 * Phase 7: hero+tiles · katalog+CTA · FAQ+quote
 * Phase 8: testimonial+trust · project-gallery+CTA · article-list stub
 */
export const BUILTIN_CANVAS_PATTERNS: CanvasPatternDefinition[] = [
  // —— Yapı (Odoo Website Edit: Title / Cover / Columns ruhu) ——
  {
    id: "structure-title",
    label: "Başlık bloğu",
    description: "Title — tek satır heading + metin",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "heading",
                config: {
                  text: "Bölüm başlığı",
                  titleAlign: "left",
                },
              },
              {
                type: "text",
                config: {
                  text: "Kısa destek cümlesi — içeriği düzenleyin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-cover",
    label: "Kapak (Cover)",
    description: "Full-bleed hero — cover ruhu",
    category: "structure",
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
                  headline: "Kapak başlığı",
                  support: "Hero cover — CTA ve görseli ayarlardan düzenleyin.",
                  ctaPrimaryLabel: "Keşfet",
                  ctaPrimaryHref: "/",
                  ctaSecondaryLabel: "İletişim",
                  ctaSecondaryHref: "/iletisim",
                  alt: "Kapak görseli",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-columns-2",
    label: "2 sütun",
    description: "Columns — 6/6 heading + metin",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 6,
            widgets: [
              {
                type: "heading",
                config: { text: "Sol sütun" },
              },
              {
                type: "text",
                config: { text: "İki sütunlu düzen — sol hücre." },
              },
            ],
          },
          {
            span: 6,
            widgets: [
              {
                type: "heading",
                config: { text: "Sağ sütun" },
              },
              {
                type: "text",
                config: { text: "İki sütunlu düzen — sağ hücre." },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-columns-3",
    label: "3 sütun",
    description: "Columns — 4/4/4 kart iskeleti",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 4,
            widgets: [
              {
                type: "heading",
                config: { text: "Sütun 1" },
              },
              {
                type: "text",
                config: { text: "Üç sütun — birinci." },
              },
            ],
          },
          {
            span: 4,
            widgets: [
              {
                type: "heading",
                config: { text: "Sütun 2" },
              },
              {
                type: "text",
                config: { text: "Üç sütun — ikinci." },
              },
            ],
          },
          {
            span: 4,
            widgets: [
              {
                type: "heading",
                config: { text: "Sütun 3" },
              },
              {
                type: "text",
                config: { text: "Üç sütun — üçüncü." },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-callout",
    label: "Vurgu bandı",
    description: "Callout — dikkat bandı (building block)",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "callout",
                config: {
                  title: "Önemli not",
                  text: "Ziyaretçiye kısa uyarı veya bilgilendirme — içeriği düzenleyin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-media-text",
    label: "Görsel + metin",
    description: "Media-Text — 6/6 görsel solda",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 6,
            widgets: [
              {
                type: "image",
                config: { alt: "Bölüm görseli", src: "", mediaId: "" },
              },
            ],
          },
          {
            span: 6,
            widgets: [
              {
                type: "heading",
                config: { text: "Görsel yanında başlık" },
              },
              {
                type: "text",
                config: {
                  text: "Medya + metin bloğu — görseli medya kütüphanesinden seçin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-text-media",
    label: "Metin + görsel",
    description: "Text-Media — 6/6 görsel sağda",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 6,
            widgets: [
              {
                type: "heading",
                config: { text: "Metin yanında görsel" },
              },
              {
                type: "text",
                config: {
                  text: "Metin + medya bloğu — sağ hücreye görsel ekleyin.",
                },
              },
            ],
          },
          {
            span: 6,
            widgets: [
              {
                type: "image",
                config: { alt: "Bölüm görseli", src: "", mediaId: "" },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-cta",
    label: "CTA şeridi",
    description: "Form/CTA — teklif quote-form bandı",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "quote-form",
                config: {
                  heading: "Harekete geçin",
                  lead: "Kısa CTA şeridi — form alanlarını ayarlardan düzenleyin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-faq",
    label: "SSS bloğu",
    description: "FAQ — sık sorulanlar iskeleti",
    category: "structure",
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
                  lead: "SSS bloğu — maddeleri ayarlardan düzenleyin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-trust",
    label: "Güven şeridi",
    description: "Trust — sayaç / kanıt bandı",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "trust-counters",
                config: {
                  heading: "Neden biz?",
                  lead: "Güven şeridi — sayaç yuvalarını düzenleyin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "structure-quote",
    label: "Alıntı / referans",
    description: "Quote — testimonial iskeleti",
    category: "structure",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "testimonial",
                config: {
                  heading: "Müşteri görüşü",
                  lead: "Alıntı bloğu — maddeleri ayarlardan düzenleyin.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  // —— İçerik kalıpları ——
  {
    id: "hero-tiles",
    label: "Hero + kategoriler",
    description: "Hero slideshow + category-tiles satırı",
    category: "content",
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
    category: "content",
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
    category: "content",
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
  {
    id: "testimonial-trust",
    label: "Referans + güven",
    description: "testimonial + trust-counters (sahte yıldız yok)",
    category: "content",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "testimonial",
                config: {
                  heading: "Müşteri görüşleri",
                  lead: "Sözlü sosyal kanıt — sayısal sayaçlardan ayrı.",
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
                type: "trust-counters",
                config: {
                  heading: "Neden biz?",
                  lead: "Ölçüye göre imalat, yerinde montaj ve sevkiyat.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "project-gallery-cta",
    label: "Projeler + CTA",
    description: "project-gallery + teklif quote-form",
    category: "content",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "project-gallery",
                config: {
                  heading: "Projeler",
                  lead: "Referans kurulum örnekleri — tüm liste için /projeler.",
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
                  heading: "Projenizi konuşalım",
                  lead: "Benzer bir kurulum için teklif formu.",
                  submitAction: "/teklif",
                },
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "article-list-stub",
    label: "Yazı listesi (stub)",
    description: "heading + text stub → /yazi (article-grid widget yok)",
    category: "content",
    rows: [
      {
        cells: [
          {
            span: 12,
            widgets: [
              {
                type: "heading",
                config: { text: "Yazılar" },
              },
              {
                type: "text",
                config: {
                  text: "Yazı listesi stub — canlı liste Public /yazi. Article-grid widget yok; bu kalıp iskelet metnidir. Marketplace pattern store OUT.",
                },
              },
              {
                type: "callout",
                config: {
                  title: "Devam",
                  text: "Tüm yazılar için /yazi · tek yazı /yazi/{slug}.",
                },
              },
            ],
          },
        ],
      },
    ],
  },
];

let registered = false;

/** Builtin pattern contribution (idempotent). */
export function registerBuiltinCanvasPatterns(): void {
  if (registered) return;
  for (const pattern of BUILTIN_CANVAS_PATTERNS) {
    registerCanvasPattern(pattern);
  }
  registered = true;
}

/** @deprecated Prefer listCanvasPatterns() — geriye uyum. */
export const CANVAS_PATTERNS = BUILTIN_CANVAS_PATTERNS;
