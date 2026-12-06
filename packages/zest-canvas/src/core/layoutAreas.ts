/** Core `ZestWidgetPlacement` Area adları — ASP.NET MVC Area değil. */

export const LAYOUT_AREAS = ["header", "content", "footer", "pane"] as const;

export type LayoutArea = (typeof LAYOUT_AREAS)[number];

export const DEFAULT_LAYOUT_AREA: LayoutArea = "content";

export const LAYOUT_AREA_LABELS: Record<LayoutArea, string> = {
  header: "Üst bilgi",
  content: "Ana (main)",
  footer: "Alt bilgi",
  pane: "Bölge (pane)",
};

/** Kısa etiket — switcher chip’te header/main/footer görünürlüğü. */
export const LAYOUT_AREA_SHORT: Record<LayoutArea, string> = {
  header: "header",
  content: "main",
  footer: "footer",
  pane: "pane",
};

export const LAYOUT_AREA_HINTS: Record<LayoutArea, string> = {
  header:
    "Üst bilgi Area — tema header zone / pane atamaları. Canvas satırları Ana (main) Area’dadır.",
  content:
    "Ana (main) Area — satır / hücre / widget canvas buradadır. Soldan kalıp veya + Satır ekleyin.",
  footer:
    "Alt bilgi Area — tema footer zone / pane atamaları. Canvas satırları Ana (main) Area’dadır.",
  pane: "Bölge (pane) — yan panel zone atamaları. Content canvas birincil kalır.",
};

export function isLayoutArea(value: string): value is LayoutArea {
  return (LAYOUT_AREAS as readonly string[]).includes(value);
}

export function normalizeLayoutArea(
  value: string | null | undefined,
): LayoutArea {
  const v = (value ?? "").trim().toLowerCase();
  return isLayoutArea(v) ? v : DEFAULT_LAYOUT_AREA;
}
