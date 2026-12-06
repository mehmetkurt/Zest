import { widgetRegistry } from "./registry";
import type { WidgetDefinition } from "./types";
import {
  ALIGN_OPTIONS,
  ICON_POSITION_OPTIONS,
  TITLE_ICON_OPTIONS,
} from "./types";

/** HtmlContent-benzeri başlık polish — align / ikon / renk şemada. */
const heading: WidgetDefinition = {
  type: "heading",
  label: "Başlık",
  description: "Sayfa veya bölüm başlığı (hizalama + ikon + renk)",
  defaultConfig: {
    text: "Yeni başlık",
    titleAlign: "left",
    showTitleIcon: false,
    titleIcon: "file-lines",
    titleIconPosition: "before",
    titleColor: "",
    titleIconColor: "",
  },
  fields: [
    { key: "text", label: "İçerik", kind: "textarea", group: "İçerik" },
    {
      key: "titleAlign",
      label: "Hizalama",
      kind: "align",
      options: ALIGN_OPTIONS,
      group: "Görünüm",
    },
    {
      key: "showTitleIcon",
      label: "Başlık ikonu göster",
      kind: "boolean",
      group: "İkon",
    },
    {
      key: "titleIcon",
      label: "İkon",
      kind: "icon",
      options: TITLE_ICON_OPTIONS,
      group: "İkon",
      hint: "Göster kapalıysa saklanır; «Yok» ile temizlenir.",
    },
    {
      key: "titleIconPosition",
      label: "İkon konumu",
      kind: "select",
      options: ICON_POSITION_OPTIONS,
      group: "İkon",
    },
    {
      key: "titleColor",
      label: "Metin rengi",
      kind: "color",
      group: "Renk",
      resetLabel: "Sıfırla",
      hint: "Boş = tema varsayılanı",
    },
    {
      key: "titleIconColor",
      label: "İkon rengi",
      kind: "color",
      group: "Renk",
      resetLabel: "Sıfırla",
      hint: "Boş = accent varsayılanı",
    },
  ],
  preview: (config) => {
    const text = String(config.text ?? "—");
    const align = String(config.titleAlign ?? "left");
    return align !== "left" ? `${text} · ${align}` : text;
  },
};

const text: WidgetDefinition = {
  type: "text",
  label: "Metin",
  description: "Serbest metin gövdesi",
  defaultConfig: { text: "Yeni metin", textAlign: "left", textColor: "" },
  fields: [
    { key: "text", label: "İçerik", kind: "textarea", group: "İçerik" },
    {
      key: "textAlign",
      label: "Hizalama",
      kind: "align",
      options: ALIGN_OPTIONS,
      group: "Görünüm",
    },
    {
      key: "textColor",
      label: "Metin rengi",
      kind: "color",
      group: "Görünüm",
      resetLabel: "Sıfırla",
    },
  ],
  preview: (config) => String(config.text ?? "—"),
};

const image: WidgetDefinition = {
  type: "image",
  label: "Görsel",
  description: "Admin medya kütüphanesinden seçilen görsel",
  defaultConfig: { alt: "Görsel", src: "", mediaId: "" },
  fields: [
    {
      key: "src",
      label: "Görsel",
      kind: "media",
      group: "Medya",
      hint: "Admin /admin/api/media — Medyadan seç veya URL",
    },
    {
      key: "alt",
      label: "Alt metin",
      kind: "text",
      group: "Medya",
      hint: "Erişilebilirlik — picker seçiminde dosya adından doldurulabilir",
    },
  ],
  preview: (config) => {
    const alt = String(config.alt ?? "");
    const src = String(config.src ?? "");
    if (alt) return alt;
    if (src) return src;
    return "Görsel yok";
  },
};

/** Örnek paket `codeislife.Zest.Widget.Callout` — HtmlContent-benzeri başlık ayarları. */
const callout: WidgetDefinition = {
  type: "callout",
  label: "Vurgu kutusu",
  description: "Önemli not — başlık hizası/ikon/renk şemada (örnek paket)",
  defaultConfig: {
    title: "Not",
    text: "Önemli bir bilgi",
    titleAlign: "left",
    showTitleIcon: true,
    titleIcon: "info",
    titleIconPosition: "before",
    titleColor: "",
    titleIconColor: "",
  },
  fields: [
    { key: "title", label: "Başlık", kind: "text", group: "İçerik" },
    { key: "text", label: "İçerik", kind: "textarea", group: "İçerik" },
    {
      key: "titleAlign",
      label: "Başlık hizası",
      kind: "align",
      options: ALIGN_OPTIONS,
      group: "Görünüm",
    },
    {
      key: "showTitleIcon",
      label: "Başlık ikonu göster",
      kind: "boolean",
      group: "İkon",
    },
    {
      key: "titleIcon",
      label: "İkon",
      kind: "icon",
      options: TITLE_ICON_OPTIONS,
      group: "İkon",
    },
    {
      key: "titleIconPosition",
      label: "İkon konumu",
      kind: "select",
      options: ICON_POSITION_OPTIONS,
      group: "İkon",
    },
    {
      key: "titleColor",
      label: "Başlık rengi",
      kind: "color",
      group: "Renk",
      resetLabel: "Sıfırla",
    },
    {
      key: "titleIconColor",
      label: "İkon rengi",
      kind: "color",
      group: "Renk",
      resetLabel: "Sıfırla",
    },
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
    ctaPrimaryHref: "/teklif",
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

/** Paket `codeislife.Zest.Widget.QuoteForm` — Teklif Al (ürün prefıll + KVKK). */
const quoteForm: WidgetDefinition = {
  type: "quote-form",
  label: "Teklif formu",
  description: "Teklif Al — ürün prefıll, telefon, KVKK onay; sepet yok",
  defaultConfig: {
    formSlug: "teklif",
    heading: "Teklif Al",
    lead: "Ürün ve iletişim bilgilerinizi bırakın; ekibimiz dönüş yapsın.",
    submitLabel: "Teklif Gönder",
    submitAction: "/teklif",
    kvkkHref: "/kvkk",
    kvkkLabel: "KVKK aydınlatma metnini okudum ve kabul ediyorum.",
    productSlug: "",
    productTitle: "",
    successMessage: "Talebiniz alındı. En kısa sürede dönüş yapacağız.",
  },
  fields: [
    { key: "formSlug", label: "Form slug", kind: "text" },
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    { key: "submitLabel", label: "Gönder düğmesi", kind: "text" },
    { key: "submitAction", label: "Form action", kind: "text" },
    { key: "kvkkHref", label: "KVKK linki", kind: "text" },
    { key: "kvkkLabel", label: "KVKK etiketi", kind: "text" },
    { key: "productSlug", label: "Ürün slug (prefıll)", kind: "text" },
    { key: "productTitle", label: "Ürün adı (prefıll)", kind: "text" },
    { key: "successMessage", label: "Başarı mesajı", kind: "textarea" },
  ],
  preview: (config) => {
    const heading = String(config.heading ?? "Teklif Al");
    const product = String(config.productTitle || config.productSlug || "");
    return product ? `${heading} · ${product}` : heading;
  },
};

/** Paket `codeislife.Zest.Widget.TrustCounters` — gerçek içerik yuvaları (sahte yıldız yok). */
const trustCounters: WidgetDefinition = {
  type: "trust-counters",
  label: "Güven sayaçları",
  description: "Yıl / sevkiyat / montaj yuvaları — sahte yıldız yok",
  defaultConfig: {
    heading: "Neden biz?",
    lead: "Ölçüye göre imalat, yerinde montaj ve Türkiye geneli sevkiyat.",
    countersJson: `[
  {"value": "15+", "label": "Yıl tecrübe", "hint": ""},
  {"value": "TR", "label": "Türkiye geneli sevkiyat", "hint": ""},
  {"value": "Montaj", "label": "Yerinde kurulum", "hint": ""}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    { key: "countersJson", label: "Sayaç listesi (JSON)", kind: "textarea" },
  ],
  preview: (config) => String(config.heading ?? "Güven sayaçları"),
};

/** Paket `codeislife.Zest.Widget.ProjectGallery` — seçili kartlar veya queryMode canlı project CT. */
const projectGallery: WidgetDefinition = {
  type: "project-gallery",
  label: "Proje galerisi",
  description: "Proje kartları veya queryMode — /projeler; sahte yıldız yok",
  defaultConfig: {
    heading: "Projeler",
    lead: "Referans kurulum örnekleri — tüm liste için /projeler.",
    queryMode: false,
    limit: "6",
    itemsJson: `[
  {"title": "Kurulum örneği A", "caption": "Yerinde montaj", "imageSrc": "", "imageAlt": "Kurulum örneği A", "href": "/projeler/ornek-kurulum-a"},
  {"title": "Kurulum örneği B", "caption": "Özel ölçü", "imageSrc": "", "imageAlt": "Kurulum örneği B", "href": "/projeler/ornek-kurulum-b"},
  {"title": "Kurulum örneği C", "caption": "Teslim", "imageSrc": "", "imageAlt": "Kurulum örneği C", "href": ""}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    {
      key: "queryMode",
      label: "Canlı katalog (queryMode)",
      kind: "boolean",
      hint: "Açıkken project CT sorgusu; kapalıysa itemsJson.",
    },
    { key: "limit", label: "Limit (query)", kind: "text" },
    { key: "itemsJson", label: "Proje listesi (JSON)", kind: "textarea" },
  ],
  preview: (config) => String(config.heading ?? "Projeler"),
};

/** Paket `codeislife.Zest.Widget.SpecList` — teknik özellik label/value. */
const specList: WidgetDefinition = {
  type: "spec-list",
  label: "Özellik listesi",
  description: "Teknik özellik satırları (label + value) — ürün detay canvas; sepet yok",
  defaultConfig: {
    heading: "Teknik özellikler",
    lead: "",
    specsJson: `[
  {"label": "Ölçü", "value": "Özel üretim"},
  {"label": "Malzeme", "value": "Galvaniz / paslanmaz"},
  {"label": "Sevkiyat", "value": "Türkiye geneli"}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    { key: "specsJson", label: "Özellik listesi (JSON)", kind: "textarea" },
  ],
  preview: (config) => String(config.heading ?? "Teknik özellikler"),
};

/** Paket `codeislife.Zest.Widget.ProductGrid` — seçili kartlar veya queryMode canlı katalog. */
const productGrid: WidgetDefinition = {
  type: "product-grid",
  label: "Ürün ızgarası",
  description: "Seçili ürün kartları veya queryMode — show-price, Teklif CTA, Tümü → /urunler; sepet yok",
  defaultConfig: {
    heading: "Ürünler",
    lead: "Seçili ürünler — tüm katalog için Tümü’ne gidin.",
    viewAllLabel: "Tümü",
    viewAllHref: "/urunler",
    queryMode: false,
    kategori: "",
    q: "",
    sirala: "tarih",
    limit: 6,
    productsJson: `[
  {"title": "Örnek ürün A", "slug": "ornek-urun-a", "summary": "Kısa özet", "imageSrc": "", "imageAlt": "Örnek ürün A", "price": "", "showPrice": false},
  {"title": "Örnek ürün B", "slug": "ornek-urun-b", "summary": "Kısa özet", "imageSrc": "", "imageAlt": "Örnek ürün B", "price": "", "showPrice": false}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    { key: "viewAllLabel", label: "Tümü etiketi", kind: "text" },
    { key: "viewAllHref", label: "Tümü linki", kind: "text" },
    {
      key: "queryMode",
      label: "Canlı katalog (queryMode)",
      kind: "boolean",
      hint: "Açıkken ürün CT sorgusu; kapalıysa productsJson.",
    },
    {
      key: "kategori",
      label: "Kategori",
      kind: "relation",
      relation: "product-category",
      hint: "Kategori slug (catalog)",
    },
    { key: "q", label: "Arama (query)", kind: "text" },
    {
      key: "sirala",
      label: "Sırala",
      kind: "select",
      options: [
        { value: "tarih", label: "Tarih" },
        { value: "ad", label: "Ad" },
        { value: "sort-order", label: "Sıra" },
      ],
    },
    { key: "limit", label: "Limit (query)", kind: "number" },
    {
      key: "featuredProductPath",
      label: "Öne çıkan alan yolu",
      kind: "related",
      relation: "product",
      hint: "örn. product.title (kolon üretmez)",
    },
    {
      key: "productsJson",
      label: "Ürün listesi",
      kind: "list",
      hint: "JSON dizi — tekrarlayan kartlar",
    },
  ],
  preview: (config) => String(config.heading ?? "Ürünler"),
};

/** Paket `codeislife.Zest.Widget.Faq` — sevkiyat / özel ölçü SSS. */
const faq: WidgetDefinition = {
  type: "faq",
  label: "SSS",
  description: "Sevkiyat / özel ölçü / montaj SSS (native accordion)",
  defaultConfig: {
    heading: "Sıkça sorulan sorular",
    lead: "Sevkiyat, özel ölçü üretim ve yerinde montaj hakkında.",
    itemsJson: `[
  {"question": "Türkiye geneli sevkiyat yapıyor musunuz?", "answer": "Evet. Ürünleri Türkiye geneline sevk ediyoruz; süre ve ücret teklif aşamasında netleşir."},
  {"question": "Özel ölçü üretim mümkün mü?", "answer": "Evet. Büyükbaş ve küçükbaş ekipmanlarını ölçüye göre imal ediyoruz; ihtiyacınızı teklif formunda belirtin."},
  {"question": "Yerinde montaj hizmetiniz var mı?", "answer": "Evet. Kurulum ve yerinde montaj desteği sunuyoruz; kapsam projeye göre planlanır."},
  {"question": "Teklif nasıl alınır?", "answer": "Teklif Al formunu doldurun veya telefon / WhatsApp ile ulaşın. Ürün sayfasından da doğrudan talep açabilirsiniz."}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    {
      key: "itemsJson",
      label: "Soru listesi",
      kind: "list",
      hint: "JSON dizi — question/answer",
    },
  ],
  preview: (config) => String(config.heading ?? "SSS"),
};

/** Paket `codeislife.Zest.Widget.Testimonial` — alıntı / ad / rol; sahte yıldız yok. */
const testimonial: WidgetDefinition = {
  type: "testimonial",
  label: "Referans alıntı",
  description: "Sözlü sosyal kanıt — quote/name/role; sahte yıldız yok",
  defaultConfig: {
    heading: "Müşteri görüşleri",
    lead: "Kısa alıntılar — sayısal sayaçlardan ayrı sözlü kanıt.",
    itemsJson: `[
  {"quote": "Ölçüye göre üretim ve yerinde montaj süreci net ilerledi.", "name": "Ahmet K.", "role": "İşletme sahibi"},
  {"quote": "Teslim ve kurulum planı teklif aşamasında netleşti.", "name": "Selin Y.", "role": "Proje sorumlusu"},
  {"quote": "Teknik ekip ihtiyaçlarımızı doğru anladı.", "name": "Murat D.", "role": "Çiftlik yöneticisi"}
]`,
  },
  fields: [
    { key: "heading", label: "Başlık", kind: "text" },
    { key: "lead", label: "Destek metni", kind: "textarea" },
    {
      key: "itemsJson",
      label: "Alıntı listesi",
      kind: "list",
      hint: "quote / name / role — list repeater",
    },
  ],
  preview: (config) => String(config.heading ?? "Referans alıntı"),
};

const placementByType: Record<
  string,
  { allowedParents: string[]; allowInAreas: string[] }
> = {
  heading: {
    allowedParents: ["*"],
    allowInAreas: ["content", "header", "footer", "pane"],
  },
  text: {
    allowedParents: ["*"],
    allowInAreas: ["content", "header", "footer", "pane"],
  },
  image: {
    allowedParents: ["*"],
    allowInAreas: ["content", "header", "footer", "pane"],
  },
  callout: {
    allowedParents: ["*"],
    allowInAreas: ["content", "pane", "footer"],
  },
  "hero-slideshow": { allowedParents: [], allowInAreas: ["content"] },
  "category-tiles": { allowedParents: [], allowInAreas: ["content"] },
  "quote-form": { allowedParents: [], allowInAreas: ["content", "pane"] },
  "trust-counters": { allowedParents: [], allowInAreas: ["content", "footer"] },
  "project-gallery": { allowedParents: [], allowInAreas: ["content"] },
  "product-grid": { allowedParents: [], allowInAreas: ["content"] },
  "spec-list": { allowedParents: [], allowInAreas: ["content"] },
  faq: { allowedParents: [], allowInAreas: ["content"] },
  testimonial: { allowedParents: [], allowInAreas: ["content"] },
};

let registered = false;

/** Builtin + paket tipi kayıtları (idempotent); marketplace yok. */
export function registerBuiltinWidgets(): void {
  if (registered) return;
  for (const def of [
    heading,
    text,
    image,
    callout,
    heroSlideshow,
    categoryTiles,
    quoteForm,
    trustCounters,
    projectGallery,
    productGrid,
    specList,
    faq,
    testimonial,
  ]) {
    const placement = placementByType[def.type];
    widgetRegistry.register(
      placement
        ? {
            ...def,
            allowedParents: placement.allowedParents,
            allowInAreas: placement.allowInAreas,
          }
        : def,
    );
  }
  registered = true;
}
