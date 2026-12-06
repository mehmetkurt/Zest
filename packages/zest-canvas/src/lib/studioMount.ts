/** Host `data-studio` → island mode. Feature yoksa "0" / yok → fallback. */

export type StudioMountMode = "studio" | "fallback";

export function resolveStudioMountMode(
  dataStudio: string | null | undefined,
): StudioMountMode {
  return dataStudio === "1" ? "studio" : "fallback";
}

export function isStudioMode(dataStudio: string | null | undefined): boolean {
  return resolveStudioMountMode(dataStudio) === "studio";
}

/** Immersive Page Studio shell — `data-immersive=1` (Feature açık edit). */
export function isImmersiveStudio(
  dataImmersive: string | null | undefined,
): boolean {
  return dataImmersive === "1";
}

/** Close hedefi — boşsa immersive için sayfa listesi. */
export function resolveStudioCloseUrl(
  dataCloseUrl: string | null | undefined,
  immersive: boolean,
): string | undefined {
  const trimmed = dataCloseUrl?.trim();
  if (trimmed) return trimmed;
  return immersive ? "/admin/pages" : undefined;
}
