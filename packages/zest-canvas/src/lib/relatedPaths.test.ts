import { describe, expect, it } from "vitest";
import { relatedPathSuggestions } from "./relatedPaths";

describe("relatedPathSuggestions", () => {
  it("returns product paths by default", () => {
    expect(relatedPathSuggestions(undefined)).toContain("product.slug");
    expect(relatedPathSuggestions("product")).toContain("product.sku");
  });

  it("returns page paths for page target", () => {
    expect(relatedPathSuggestions("page")).toEqual([
      "page.title",
      "page.slug",
      "page.status",
    ]);
  });

  it("falls back for unknown alias", () => {
    expect(relatedPathSuggestions("custom-ct")).toEqual([
      "custom-ct.title",
      "custom-ct.slug",
    ]);
  });
});
