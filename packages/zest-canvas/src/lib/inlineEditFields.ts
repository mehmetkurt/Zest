/**
 * Canvas inline text edit — hangi widget tipi hangi config alanlarını
 * contenteditable ile düzenler (çift tık / Enter).
 * Settings drawer hâlâ tam şema için kaynak doğruluk.
 */

export type InlineFieldSpec = {
  key: string;
  /** Tek satır Enter = commit. */
  multiline?: boolean;
  as?: "h1" | "h2" | "h3" | "p" | "span" | "strong";
  fallback?: string;
  className: string;
};

const HEADING: InlineFieldSpec[] = [
  {
    key: "text",
    as: "h2",
    fallback: "Başlık",
    className: "zc-live-heading",
    multiline: false,
  },
];

const TEXT: InlineFieldSpec[] = [
  {
    key: "text",
    as: "p",
    fallback: "Metin",
    className: "zc-live-text",
    multiline: true,
  },
];

const CALLOUT: InlineFieldSpec[] = [
  {
    key: "title",
    as: "strong",
    fallback: "Not",
    className: "zc-live-callout-title",
    multiline: false,
  },
  {
    key: "text",
    as: "p",
    fallback: "",
    className: "zc-live-callout-text",
    multiline: true,
  },
];

const HERO: InlineFieldSpec[] = [
  {
    key: "eyebrow",
    as: "p",
    fallback: "",
    className: "zc-live-hero-eyebrow",
    multiline: false,
  },
  {
    key: "headline",
    as: "h1",
    fallback: "Hero başlık",
    className: "zc-live-hero-headline",
    multiline: false,
  },
  {
    key: "support",
    as: "p",
    fallback: "",
    className: "zc-live-hero-support",
    multiline: true,
  },
  {
    key: "ctaPrimaryLabel",
    as: "span",
    fallback: "CTA",
    className: "zc-live-cta zc-live-cta--primary",
    multiline: false,
  },
  {
    key: "ctaSecondaryLabel",
    as: "span",
    fallback: "",
    className: "zc-live-cta zc-live-cta--secondary",
    multiline: false,
  },
];

const BY_TYPE: Record<string, InlineFieldSpec[]> = {
  heading: HEADING,
  text: TEXT,
  callout: CALLOUT,
  "hero-slideshow": HERO,
};

/** Inline düzenlenebilir alanlar; yoksa boş (fallback kart). */
export function inlineFieldsFor(widgetType: string): InlineFieldSpec[] {
  return BY_TYPE[widgetType] ?? [];
}

export function supportsInlineEdit(widgetType: string): boolean {
  return inlineFieldsFor(widgetType).length > 0;
}
