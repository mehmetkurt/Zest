/** B3 — üç panel kimlikleri (Palette | Canvas | Properties). */
export const STUDIO_PANELS = ["palette", "canvas", "properties"] as const;

export type StudioPanelId = (typeof STUDIO_PANELS)[number];

export function isThreePanelLayout(dataLayout: string | null | undefined): boolean {
  return dataLayout === "three-panel";
}
