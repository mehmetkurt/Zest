/** Canvas DTO — Core `CanvasRow` / `CanvasCell` / `CanvasWidget` ile uyumlu. */

export type { WidgetType } from "../widgets/types";
export { listWidgetOptions as WIDGET_TYPES_FROM_REGISTRY } from "../widgets/registry";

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
  /** left|center|right — içerik hizası */
  align?: string | null;
}

export interface CanvasRow {
  id: string;
  cells: CanvasCell[];
  /** none|sm|md|lg — hücreler arası boşluk */
  gap?: string | null;
  /** visible|hidden */
  visibility?: string | null;
  /** #hex veya CSS renk */
  background?: string | null;
  /** none|sm|md|lg — dikey padding */
  padding?: string | null;
  /** left|center|right */
  align?: string | null;
}
