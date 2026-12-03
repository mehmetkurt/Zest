import { widgetRegistry } from "./registry";
import type { WidgetDefinition } from "./types";

const heading: WidgetDefinition = {
  type: "heading",
  label: "Başlık",
  description: "Sayfa veya bölüm başlığı",
  defaultConfig: { text: "Yeni başlık" },
  fields: [{ key: "text", label: "İçerik", kind: "textarea" }],
  preview: (config) => String(config.text ?? "—"),
};

const text: WidgetDefinition = {
  type: "text",
  label: "Metin",
  description: "Serbest metin gövdesi",
  defaultConfig: { text: "Yeni metin" },
  fields: [{ key: "text", label: "İçerik", kind: "textarea" }],
  preview: (config) => String(config.text ?? "—"),
};

const image: WidgetDefinition = {
  type: "image",
  label: "Görsel",
  description: "Admin medya kütüphanesinden seçilen görsel",
  defaultConfig: { alt: "Görsel", src: "", mediaId: "" },
  fields: [
    { key: "alt", label: "Alt metin", kind: "text" },
    { key: "src", label: "Kaynak", kind: "media" },
  ],
  preview: (config) => {
    const alt = String(config.alt ?? "");
    const src = String(config.src ?? "");
    if (alt) return alt;
    if (src) return src;
    return "Görsel yok";
  },
};

/** Örnek paket `codeislife.Zest.Widget.Callout` ile tip id eşleşmesi (Public strategy coexist). */
const callout: WidgetDefinition = {
  type: "callout",
  label: "Vurgu kutusu",
  description: "Önemli not veya uyarı metni (örnek widget paketi)",
  defaultConfig: { title: "Not", text: "Önemli bir bilgi" },
  fields: [
    { key: "title", label: "Başlık", kind: "text" },
    { key: "text", label: "İçerik", kind: "textarea" },
  ],
  preview: (config) => {
    const title = String(config.title ?? "");
    const text = String(config.text ?? "");
    if (title && text) return `${title}: ${text}`;
    return title || text || "—";
  },
};

/** Paket `codeislife.Zest.Widget.Hero` — tip id `hero-slideshow` (zorunlu CTA). */
const heroSlideshow: WidgetDefinition = {
  type: "hero-slideshow",
  label: "Hero",
  description: "Full-bleed hero (eyebrow + H1 + destek + zorunlu CTA)",
  defaultConfig: {
    eyebrow: "Usta Yapı Makine",
    headline: "Özel üretim çiftlik ekipmanları",
    support: "Büyükbaş ve küçükbaş için ölçüye göre imalat, yerinde montaj.",
    src: "",
    alt: "Ahır kurulumu",
    mediaId: "",
    ctaPrimaryLabel: "Teklif Al",
    ctaPrimaryHref: "/iletisim",
    ctaSecondaryLabel: "Ürünleri İncele",
    ctaSecondaryHref: "/urunler",
  },
  fields: [
    { key: "eyebrow", label: "Eyebrow", kind: "text" },
    { key: "headline", label: "Başlık", kind: "text" },
    { key: "support", label: "Destek cümlesi", kind: "textarea" },
    { key: "src", label: "Görsel", kind: "media" },
    { key: "alt", label: "Görsel alt", kind: "text" },
    { key: "ctaPrimaryLabel", label: "Birincil CTA", kind: "text" },
    { key: "ctaPrimaryHref", label: "Birincil CTA link", kind: "text" },
    { key: "ctaSecondaryLabel", label: "İkincil CTA", kind: "text" },
    { key: "ctaSecondaryHref", label: "İkincil CTA link", kind: "text" },
  ],
  preview: (config) => {
    const headline = String(config.headline ?? "");
    const cta = String(config.ctaPrimaryLabel ?? "Teklif Al");
    if (headline) return `${headline} · ${cta}`;
    return cta || "—";
  },
};

/** Paket `codeislife.Zest.Widget.CategoryTiles` — Büyükbaş/Küçükbaş mozaik. */
const categoryTiles: WidgetDefinition = {
  type: "category-tiles",
  label: "Kategori karoları",
  description: "Büyükbaş / Küçükbaş odaklı kategori mozaiği",
  defaultConfig: {
    heading: "Kategoriler",
    tilesJson: `[
  {"title": "Büyükbaş", "href": "/urunler/buyukbas", "imageSrc": "", "imageAlt": "Büyükbaş ekipman"},
  {"title": "Küçükbaş", "href": "/urunler/kucukbas", "imageSrc": "", "imageAlt": "Küçükbaş ekipman"}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "tilesJson", label: "Karo listesi (JSON)", kind: "textarea" },
  ],
  preview: (config) => {
    const heading = String(config.heading ?? "");
    return heading || "Kategoriler";
  },
};

let registered = false;

/** Builtin + paket tipi kayıtları (idempotent); marketplace yok. */
export function registerBuiltinWidgets(): void {
  if (registered) return;
  for (const def of [heading, text, image, callout, heroSlideshow, categoryTiles]) {
    widgetRegistry.register(def);
  }
  registered = true;
}
