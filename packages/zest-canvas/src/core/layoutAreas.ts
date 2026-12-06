/** Core `ZestWidgetPlacement` Area adları — ASP.NET MVC Area değil. */

export const LAYOUT_AREAS = ["header", "content", "footer", "pane"] as const;

export type LayoutArea = (typeof LAYOUT_AREAS)[number];

export const DEFAULT_LAYOUT_AREA: LayoutArea = "content";

export const LAYOUT_AREA_LABELS: Record<LayoutArea, string> = {
  header: "Üst bilgi",
  content: "İçerik",
  footer: "Alt bilgi",
  pane: "Bölge (pane)",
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
