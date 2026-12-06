import { describe, expect, it } from "vitest";
import { selectionPath } from "./selectionPath";
import type { CanvasRow } from "../types/canvas";

const rows: CanvasRow[] = [
  {
    id: "r1",
    cells: [
      {
        id: "c1",
        span: 12,
        widgets: [{ id: "w1", type: "heading", configJson: "{}" }],
      },
    ],
  },
];

describe("selectionPath", () => {
  it("defaults to content area", () => {
    expect(selectionPath(rows, null)[0]?.kind).toBe("area");
  });

  it("builds widget breadcrumb", () => {
    const path = selectionPath(rows, {
      kind: "widget",
      rowId: "r1",
      cellId: "c1",
      widgetId: "w1",
    });
    expect(path.map((p) => p.kind)).toEqual([
      "area",
      "row",
      "cell",
      "widget",
    ]);
  });
});
