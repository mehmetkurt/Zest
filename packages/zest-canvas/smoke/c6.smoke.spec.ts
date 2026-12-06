import { expect, test, type Page } from "@playwright/test";

async function openSmoke(page: Page) {
  await page.goto("/");
  await expect(page.getByTestId("smoke-app")).toBeVisible();
}

test.describe("C6 drawer smoke", () => {
  test("opens drawer, traps focus, closes on Escape", async ({ page }) => {
    await openSmoke(page);
    await page.getByTestId("open-drawer").click();
    const drawer = page.getByTestId("drawer");
    await expect(drawer).toBeVisible();
    await expect(page.getByTestId("drawer-first")).toBeFocused();

    await page.keyboard.press("Tab");
    await expect(page.getByTestId("drawer-input")).toBeFocused();

    await page.keyboard.press("Escape");
    await expect(drawer).toHaveCount(0);
  });
});

test.describe("C6 DnD smoke", () => {
  test("pointer/touch drag reorders sortable rows", async ({ page }, testInfo) => {
    const isIos = testInfo.project.name === "ios-safari";
    await openSmoke(page);

    const order = page.getByTestId("order");
    await expect(order).toHaveText(/a\s*b\s*c/i);

    const dragA = page.getByTestId("drag-a");
    const rowC = page.getByTestId("row-c");

    const aBox = await dragA.boundingBox();
    const cBox = await rowC.boundingBox();
    if (!aBox || !cBox) throw new Error("missing boxes");

    const from = { x: aBox.x + aBox.width / 2, y: aBox.y + aBox.height / 2 };
    const to = { x: cBox.x + cBox.width / 2, y: cBox.y + cBox.height / 2 };

    // PointerSensor distance:6 — manual path with steps (dragTo flaky on FF/WebKit)
    await page.mouse.move(from.x, from.y);
    await page.mouse.down();
    if (isIos) {
      // TouchSensor activationConstraint.delay = 200
      await page.waitForTimeout(280);
    } else {
      await page.mouse.move(from.x + 10, from.y + 2, { steps: 4 });
    }
    await page.mouse.move(to.x, to.y, { steps: 24 });
    await page.mouse.up();

    await expect
      .poll(async () => (await order.innerText()).replace(/\s+/g, ""), {
        timeout: 10_000,
      })
      .not.toBe("abc");
  });
});

test.describe("C6 baseline surface", () => {
  test("reports reduced-motion probe", async ({ page }) => {
    await openSmoke(page);
    await expect(page.getByTestId("reduced-motion")).toContainText(
      /reduced-motion:/,
    );
  });
});
