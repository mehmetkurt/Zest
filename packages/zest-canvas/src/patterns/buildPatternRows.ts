import { createId } from "../lib/ids";
import type { CanvasRow } from "../types/canvas";
import { widgetRegistry } from "../widgets/registry";
import type { CanvasPatternDefinition, PatternWidgetStub } from "./types";

function configJsonFor(stub: PatternWidgetStub): string {
  if (stub.config && Object.keys(stub.config).length > 0) {
    return JSON.stringify(stub.config);
  }
  try {
    return widgetRegistry.defaultConfigJson(stub.type);
  } catch {
    return "{}";
  }
}

/** Pattern stub → yeni id’li CanvasRow[]; draft’a append için. */
export function buildPatternRows(pattern: CanvasPatternDefinition): CanvasRow[] {
  return pattern.rows.map((row) => ({
    id: createId("row"),
    cells: row.cells.map((cell) => ({
      id: createId("cell"),
      span: cell.span > 0 ? cell.span : 12,
      widgets: cell.widgets.map((w) => ({
        id: createId("wgt"),
        type: w.type,
        configJson: configJsonFor(w),
      })),
    })),
  }));
}
