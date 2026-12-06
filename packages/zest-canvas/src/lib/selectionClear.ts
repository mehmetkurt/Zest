/**
 * F3 — seçim yalnız canvas board boş tıkta temizlenir.
 * Properties rail/drawer, palette, topbar tıkları seçimi korur
 * (Mehmet: offcanvas alan tık → panel kapanıyordu; kök zc-root clear).
 */
export function clickTargetClearsSelection(
  target: EventTarget | null,
): boolean {
  if (!(target instanceof Element)) return false;

  // Özellik paneli / drawer / palette / toolbar — seçim korunur
  if (
    target.closest(
      "[data-panel='properties'],[data-panel='palette'],.zc-drawer,.zc-properties-rail,.zc-studio-top,.zc-toolbar,.zc-studio-breadcrumb",
    )
  ) {
    return false;
  }

  // Board / canvas paneli boş alanı — clear
  return Boolean(
    target.closest("[data-panel='canvas'],.zc-board,.zc-device-frame"),
  );
}
