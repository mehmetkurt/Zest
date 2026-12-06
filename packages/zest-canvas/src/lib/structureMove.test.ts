import { describe, expect, it } from "vitest";
import type { CanvasRow } from "../types/canvas";
import {
  canMoveRootRow,
  canMoveWidgetRelative,
  moveRootRow,
  moveWidgetRelative,
} from "./structureMove";

function sample(): CanvasRow[] {
  return [
    {
      id: "r1",
      cells: [
        {
          id: "c1",
          span: 12,
          widgets: [
            { id: "w1", type: "heading", configJson: "{}" },
            { id: "w2", type: "text", configJson: "{}" },
          ],
        },
      ],
    },
    {
      id: "r2",
      cells: [{ id: "c2", span: 12, widgets: [] }],
    },
  ];
}

describe("structureMove", () => {
  it("moveRootRow swaps adjacent root rows", () => {
    const next = moveRootRow(sample(), "r1", 1);
    expect(next?.map((r) => r.id)).toEqual(["r2", "r1"]);
    expect(canMoveRootRow(sample(), "r1", -1)).toBe(false);
    expect(canMoveRootRow(sample(), "r2", 1)).toBe(false);
  });

  it("moveWidgetRelative reorders within cell", () => {
    const next = moveWidgetRelative(sample(), "w1", 1);
    expect(next?.[0]?.cells[0]?.widgets.map((w) => w.id)).toEqual([
      "w2",
      "w1",
    ]);
    expect(canMoveWidgetRelative(sample(), "w1", -1)).toBe(false);
    expect(canMoveWidgetRelative(sample(), "w2", 1)).toBe(false);
  });

  it("returns null when id missing", () => {
    expect(moveRootRow(sample(), "missing", 1)).toBeNull();
    expect(moveWidgetRelative(sample(), "missing", 1)).toBeNull();
  });
});
