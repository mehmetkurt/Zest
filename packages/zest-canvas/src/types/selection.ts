import type { LayoutArea } from "../core/layoutAreas";

/** Canvas / Studio seçim — tüm `StudioElementKind`: area | row | cell | widget. */
export type Selection =
  | { kind: "area"; area: LayoutArea }
  | { kind: "row"; rowId: string }
  | { kind: "cell"; rowId: string; cellId: string }
  | { kind: "widget"; rowId: string; cellId: string; widgetId: string }
  | null;

export const STUDIO_ELEMENT_KINDS = [
  "area",
  "row",
  "cell",
  "widget",
] as const;

export type StudioElementKindSel = (typeof STUDIO_ELEMENT_KINDS)[number];

export function selectionElementKind(
  selection: Selection,
): StudioElementKindSel | null {
  return selection?.kind ?? null;
}
