import {
  LAYOUT_AREA_LABELS,
  type LayoutArea,
} from "../core/layoutAreas";
import { findWidgetDeep } from "./nestedRows";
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

  const loc = findWidgetDeep(rows, selection.widgetId);
  const widget = loc?.widget;
  const ri = rows.findIndex((r) => r.id === selection.rowId);
  const topRi =
    loc?.hostWidgetId != null
      ? rows.findIndex((r) =>
          r.cells.some((c) =>
            c.widgets.some((w) => w.id === loc.hostWidgetId),
          ),
        )
      : ri;
  const segments: PathSegment[] = [root];

  if (loc?.hostWidgetId) {
    const host = findWidgetDeep(rows, loc.hostWidgetId);
    segments.push({
      kind: "row",
      id: host?.rowId ?? selection.rowId,
      label: topRi >= 0 ? `Satır ${topRi + 1}` : "Satır",
    });
    segments.push({
      kind: "cell",
      id: host?.cellId ?? selection.cellId,
      label: "Hücre",
    });
    segments.push({
      kind: "widget",
      id: loc.hostWidgetId,
      label: host
        ? widgetRegistry.labelFor(host.widget.type)
        : "Host",
    });
    segments.push({
      kind: "row",
      id: selection.rowId,
      label: "İç satır",
    });
    segments.push({
      kind: "cell",
      id: selection.cellId,
      label: "İç hücre",
    });
  } else {
    const row = ri >= 0 ? rows[ri] : undefined;
    const ci = row?.cells.findIndex((c) => c.id === selection.cellId) ?? -1;
    segments.push({
      kind: "row",
      id: selection.rowId,
      label: ri >= 0 ? `Satır ${ri + 1}` : "Satır",
    });
    segments.push({
      kind: "cell",
      id: selection.cellId,
      label: ci >= 0 ? `Hücre ${ci + 1}` : "Hücre",
    });
  }

  segments.push({
    kind: "widget",
    id: selection.widgetId,
    label: widget ? widgetRegistry.labelFor(widget.type) : "Widget",
  });
  return segments;
}
