import { describe, expect, it } from "vitest";
import { allowsArea, allowsParent, canDrop } from "./dropPolicies";
import type { WidgetDefinition } from "../widgets/types";

const base: WidgetDefinition = {
  type: "demo",
  label: "Demo",
  defaultConfig: {},
  fields: [],
  preview: () => "demo",
};

describe("dropPolicies (StudioDropPolicy mirror)", () => {
  it("null allowInAreas is unrestricted", () => {
    expect(allowsArea(base, "content")).toBe(true);
    expect(allowsArea(base, "header")).toBe(true);
  });

  it("empty allowInAreas locks all areas", () => {
    const def = { ...base, allowInAreas: [] as string[] };
    expect(allowsArea(def, "content")).toBe(false);
  });

  it("respects allowInAreas list", () => {
    const def = { ...base, allowInAreas: ["content"] };
    expect(allowsArea(def, "content")).toBe(true);
    expect(allowsArea(def, "header")).toBe(false);
  });

  it("empty allowedParents is cell-root only", () => {
    const def = { ...base, allowedParents: [] as string[] };
    expect(allowsParent(def, null)).toBe(true);
    expect(allowsParent(def, "heading")).toBe(false);
  });

  it("canDrop combines area and parent", () => {
    const def = {
      ...base,
      allowInAreas: ["content"],
      allowedParents: ["*"],
    };
    expect(canDrop(def, "content", null)).toBe(true);
    expect(canDrop(def, "footer", "heading")).toBe(false);
  });
});
