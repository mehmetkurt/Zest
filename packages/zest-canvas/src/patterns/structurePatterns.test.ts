import { beforeAll, describe, expect, it } from "vitest";
import { buildPatternRows } from "./buildPatternRows";
import {
  listCanvasPatternsByCategory,
  registerBuiltinCanvasPatterns,
} from "./index";

describe("structure patterns (Website Edit ruhu)", () => {
  beforeAll(() => {
    registerBuiltinCanvasPatterns();
  });

  it("exposes title/cover/columns structure blocks", () => {
    const structure = listCanvasPatternsByCategory("structure");
    const ids = structure.map((p) => p.id);
    expect(ids).toContain("structure-title");
    expect(ids).toContain("structure-cover");
    expect(ids).toContain("structure-columns-2");
    expect(ids).toContain("structure-columns-3");
  });

  it("columns-2 builds 6/6 spans with existing widgets", () => {
    const [row] = buildPatternRows(
      listCanvasPatternsByCategory("structure").find(
        (p) => p.id === "structure-columns-2",
      )!,
    );
    expect(row?.cells.map((c) => c.span)).toEqual([6, 6]);
    expect(row?.cells.every((c) => c.widgets.length > 0)).toBe(true);
  });

  it("cover uses hero-slideshow widget", () => {
    const [row] = buildPatternRows(
      listCanvasPatternsByCategory("structure").find(
        (p) => p.id === "structure-cover",
      )!,
    );
    expect(row?.cells[0]?.widgets[0]?.type).toBe("hero-slideshow");
  });
});
