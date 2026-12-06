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

describe("selectionPath (B4)", () => {
  it("area-only selection", () => {
    const path = selectionPath(rows, { kind: "area", area: "footer" }, "footer");
    expect(path).toHaveLength(1);
    expect(path[0]?.kind).toBe("area");
    expect(path[0]?.id).toBe("footer");
  });

  it("builds widget breadcrumb under active area", () => {
    const path = selectionPath(
      rows,
      {
        kind: "widget",
        rowId: "r1",
        cellId: "c1",
        widgetId: "w1",
      },
      "content",
    );
    expect(path.map((p) => p.kind)).toEqual([
      "area",
      "row",
      "cell",
      "widget",
    ]);
  });
});
