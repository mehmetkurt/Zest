import { describe, expect, it } from "vitest";
import { inlineFieldsFor, supportsInlineEdit } from "./inlineEditFields";

describe("inlineEditFields", () => {
  it("supports heading/text/callout/hero", () => {
    expect(supportsInlineEdit("heading")).toBe(true);
    expect(supportsInlineEdit("text")).toBe(true);
    expect(supportsInlineEdit("callout")).toBe(true);
    expect(supportsInlineEdit("hero-slideshow")).toBe(true);
    expect(supportsInlineEdit("faq")).toBe(false);
    expect(supportsInlineEdit("image")).toBe(false);
  });

  it("maps heading to text field", () => {
    const fields = inlineFieldsFor("heading");
    expect(fields).toHaveLength(1);
    expect(fields[0]!.key).toBe("text");
    expect(fields[0]!.as).toBe("h2");
  });

  it("maps callout to title + text", () => {
    const keys = inlineFieldsFor("callout").map((f) => f.key);
    expect(keys).toEqual(["title", "text"]);
  });

  it("maps hero to eyebrow/headline/support/cta labels", () => {
    const keys = inlineFieldsFor("hero-slideshow").map((f) => f.key);
    expect(keys).toContain("headline");
    expect(keys).toContain("ctaPrimaryLabel");
  });
});
