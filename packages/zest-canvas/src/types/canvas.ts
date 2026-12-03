/** Canvas DTO — Core `CanvasRow` / `CanvasCell` / `CanvasWidget` ile uyumlu. */

export interface CanvasWidget {
  id: string;
  type: string;
  configJson?: string | null;
  nestedRows?: CanvasRow[] | null;
}

export interface CanvasCell {
  id: string;
  span: number;
  widgets: CanvasWidget[];
}

export interface CanvasRow {
  id: string;
  cells: CanvasCell[];
}

export type WidgetType = "heading" | "text" | "image";

export const WIDGET_TYPES: { type: WidgetType; label: string }[] = [
  { type: "heading", label: "Başlık" },
  { type: "text", label: "Metin" },
  { type: "image", label: "Görsel" },
];
