import {
  LAYOUT_AREA_LABELS,
  type LayoutArea,
} from "../core/layoutAreas";
import type { CanvasRow } from "../types/canvas";
import type { Selection } from "../types/selection";
import { widgetRegistry } from "../widgets/registry";

export type PathSegment = { kind: string; id: string; label: string };

function areaSegment(area: LayoutArea): PathSegment {
  return {
    kind: "area",
    id: area,
    label: LAYOUT_AREA_LABELS[area],
  };
}

/** Seçim → breadcrumb (area[/rows[i]/cells[j]/widgets[k]]). */
export function selectionPath(
  rows: CanvasRow[],
  selection: Selection | null,
  activeArea: LayoutArea = "content",
): PathSegment[] {
  if (!selection) return [areaSegment(activeArea)];

  if (selection.kind === "area") {
    return [areaSegment(selection.area)];
  }

  const root = areaSegment(activeArea);

  if (selection.kind === "row") {
    const ri = rows.findIndex((r) => r.id === selection.rowId);
    return [
      root,
      {
        kind: "row",
        id: selection.rowId,
        label: ri >= 0 ? `Satır ${ri + 1}` : "Satır",
      },
    ];
  }

  if (selection.kind === "cell") {
    const ri = rows.findIndex((r) => r.id === selection.rowId);
    const row = ri >= 0 ? rows[ri] : undefined;
    const ci = row?.cells.findIndex((c) => c.id === selection.cellId) ?? -1;
    return [
      root,
      {
        kind: "row",
        id: selection.rowId,
        label: ri >= 0 ? `Satır ${ri + 1}` : "Satır",
      },
      {
        kind: "cell",
        id: selection.cellId,
        label: ci >= 0 ? `Hücre ${ci + 1}` : "Hücre",
      },
    ];
  }

  const ri = rows.findIndex((r) => r.id === selection.rowId);
  const row = ri >= 0 ? rows[ri] : undefined;
  const ci = row?.cells.findIndex((c) => c.id === selection.cellId) ?? -1;
  const cell = ci >= 0 ? row?.cells[ci] : undefined;
  const widget = cell?.widgets.find((w) => w.id === selection.widgetId);
  return [
    root,
    {
      kind: "row",
      id: selection.rowId,
      label: ri >= 0 ? `Satır ${ri + 1}` : "Satır",
    },
    {
      kind: "cell",
      id: selection.cellId,
      label: ci >= 0 ? `Hücre ${ci + 1}` : "Hücre",
    },
    {
      kind: "widget",
      id: selection.widgetId,
      label: widget ? widgetRegistry.labelFor(widget.type) : "Widget",
    },
  ];
}
