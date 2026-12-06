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
