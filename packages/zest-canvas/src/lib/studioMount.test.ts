import { describe, expect, it } from "vitest";
import { isStudioMode, resolveStudioMountMode } from "./studioMount";

describe("studioMount (B1)", () => {
  it("enables studio only for data-studio=1", () => {
    expect(resolveStudioMountMode("1")).toBe("studio");
    expect(isStudioMode("1")).toBe(true);
  });

  it("falls back for 0, empty, missing", () => {
    expect(resolveStudioMountMode("0")).toBe("fallback");
    expect(resolveStudioMountMode("")).toBe("fallback");
    expect(resolveStudioMountMode(undefined)).toBe("fallback");
    expect(resolveStudioMountMode(null)).toBe("fallback");
    expect(isStudioMode("0")).toBe(false);
  });
});
