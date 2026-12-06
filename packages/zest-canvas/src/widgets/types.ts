/** Widget tanımları — `zest.widget.json` / Core `ZestWidgetFieldKind` ile uyumlu. */

/**
 * Ayar alanı türleri — Core enum mirror (camelCase).
 * Marketplace field builder OUT.
 */
export type WidgetFieldKind =
  | "text"
  | "textarea"
  | "media"
  | "select"
  | "boolean"
  | "color"
  | "align"
  | "icon"
  | "number"
  | "url"
  | "relation"
  | "related"
  | "list";

export interface WidgetFieldOption {
  value: string;
  label: string;
}

export interface WidgetField {
  key: string;
  label: string;
  kind: WidgetFieldKind;
  /** select / align / icon seçenekleri */
  options?: WidgetFieldOption[];
  /** Opsiyonel grup başlığı (drawer bölümü) */
  group?: string;
  /** color: varsayılanı sıfırlamak için boş string yazar */
  resetLabel?: string;
  /** boolean false / color boş için yardımcı metin */
  hint?: string;
  /** relation/related hedef (product, page, …) */
  relation?: string;
}

export interface WidgetDefinition {
  type: string;
  label: string;
  description?: string;
  defaultConfig: Record<string, unknown>;
  fields: WidgetField[];
  preview: (config: Record<string, unknown>) => string;
  /** null/undefined = unrestricted; [] = cell root only; includes * = any */
  allowedParents?: string[] | null;
  /** null/undefined = unrestricted; canvas uses content */
  allowInAreas?: string[] | null;
}

export type WidgetType = string;

/** Başlık hizası — HtmlContent TitleAlign karşılığı (şema). */
export const ALIGN_OPTIONS: WidgetFieldOption[] = [
  { value: "left", label: "Sol" },
  { value: "center", label: "Orta" },
  { value: "right", label: "Sağ" },
];

/** İkon konumu — TitleIconPosition before/after. */
export const ICON_POSITION_OPTIONS: WidgetFieldOption[] = [
  { value: "before", label: "Önünde" },
  { value: "after", label: "Sonunda" },
];

/** Küçük curated ikon seti (FA class string; marketplace yok). */
export const TITLE_ICON_OPTIONS: WidgetFieldOption[] = [
  { value: "", label: "Yok" },
  { value: "file-lines", label: "Belge" },
  { value: "info", label: "Bilgi" },
  { value: "check", label: "Onay" },
  { value: "star", label: "Yıldız" },
  { value: "wrench", label: "Anahtar" },
  { value: "truck", label: "Sevkiyat" },
];
