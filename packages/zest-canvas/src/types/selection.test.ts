import { describe, expect, it } from "vitest";
import {
  STUDIO_ELEMENT_KINDS,
  selectionElementKind,
  type Selection,
} from "./selection";

describe("selection StudioElementKind (B4)", () => {
  it("covers all kinds", () => {
    expect(STUDIO_ELEMENT_KINDS).toEqual(["area", "row", "cell", "widget"]);
  });

  it("maps selection to kind", () => {
    const area: Selection = { kind: "area", area: "header" };
    const row: Selection = { kind: "row", rowId: "r1" };
    expect(selectionElementKind(area)).toBe("area");
    expect(selectionElementKind(row)).toBe("row");
    expect(selectionElementKind(null)).toBeNull();
  });
});
