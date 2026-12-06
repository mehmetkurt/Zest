import { describe, expect, it } from "vitest";
import { hostWidgetToDefinition, normalizeFieldKind } from "./widgetsApi";

describe("normalizeFieldKind", () => {
  it("maps known kinds", () => {
    expect(normalizeFieldKind("Relation")).toBe("relation");
    expect(normalizeFieldKind("list")).toBe("list");
  });

  it("falls back unknown to text", () => {
    expect(normalizeFieldKind("nope")).toBe("text");
  });
});

describe("hostWidgetToDefinition", () => {
  it("copies fields and placement", () => {
    const def = hostWidgetToDefinition({
      type: "faq",
      label: "SSS",
      fields: [{ key: "items", label: "Items", kind: "list" }],
      allowInAreas: ["content"],
      defaultConfig: { heading: "Hi" },
    });
    expect(def.type).toBe("faq");
    expect(def.fields[0]?.kind).toBe("list");
    expect(def.allowInAreas).toEqual(["content"]);
  });
});
