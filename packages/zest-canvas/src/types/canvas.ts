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
}

export interface CanvasRow {
  id: string;
  cells: CanvasCell[];
}
