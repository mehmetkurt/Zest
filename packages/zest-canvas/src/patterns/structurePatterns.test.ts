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

  it("exposes title/cover/columns + building-block structure", () => {
    const structure = listCanvasPatternsByCategory("structure");
    const ids = structure.map((p) => p.id);
    expect(ids).toContain("structure-title");
    expect(ids).toContain("structure-cover");
    expect(ids).toContain("structure-columns-2");
    expect(ids).toContain("structure-columns-3");
    expect(ids).toContain("structure-callout");
    expect(ids).toContain("structure-media-text");
    expect(ids).toContain("structure-text-media");
    expect(ids).toContain("structure-cta");
    expect(ids).toContain("structure-faq");
    expect(ids).toContain("structure-trust");
    expect(ids).toContain("structure-quote");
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

  it("media-text is 6/6 image + heading/text", () => {
    const [row] = buildPatternRows(
      listCanvasPatternsByCategory("structure").find(
        (p) => p.id === "structure-media-text",
      )!,
    );
    expect(row?.cells.map((c) => c.span)).toEqual([6, 6]);
    expect(row?.cells[0]?.widgets[0]?.type).toBe("image");
    expect(row?.cells[1]?.widgets.map((w) => w.type)).toEqual([
      "heading",
      "text",
    ]);
  });

  it("callout / faq / cta use existing widget types only", () => {
    const byId = (id: string) =>
      listCanvasPatternsByCategory("structure").find((p) => p.id === id)!;
    expect(
      buildPatternRows(byId("structure-callout"))[0]?.cells[0]?.widgets[0]
        ?.type,
    ).toBe("callout");
    expect(
      buildPatternRows(byId("structure-faq"))[0]?.cells[0]?.widgets[0]?.type,
    ).toBe("faq");
    expect(
      buildPatternRows(byId("structure-cta"))[0]?.cells[0]?.widgets[0]?.type,
    ).toBe("quote-form");
  });
});
