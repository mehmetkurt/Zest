import { describe, expect, it } from "vitest";
import { withDraftQueryIfNeeded } from "./publicReturnUrl";

describe("withDraftQueryIfNeeded", () => {
  it("published-clean closeUrl değiştirmez", () => {
    expect(
      withDraftQueryIfNeeded("http://localhost:5122/", false, false),
    ).toBe("http://localhost:5122/");
  });

  it("unpublished Public absolute → zest_draft=1", () => {
    expect(
      withDraftQueryIfNeeded("http://localhost:5122/", true, false),
    ).toBe("http://localhost:5122/?zest_draft=1");
  });

  it("dirty Public path → zest_draft=1", () => {
    expect(withDraftQueryIfNeeded("/about", false, true)).toBe(
      "/about?zest_draft=1",
    );
  });

  it("Admin returnUrl’e draft eklemez", () => {
    expect(
      withDraftQueryIfNeeded("/admin/pages", true, true),
    ).toBe("/admin/pages");
  });

  it("mevcut zest_draft’ı korur", () => {
    expect(
      withDraftQueryIfNeeded(
        "http://localhost:5122/about?zest_draft=1",
        true,
        false,
      ),
    ).toBe("http://localhost:5122/about?zest_draft=1");
  });
});
