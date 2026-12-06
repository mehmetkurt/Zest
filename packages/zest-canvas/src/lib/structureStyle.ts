import type { CSSProperties } from "react";
import type { CanvasCell, CanvasRow } from "../types/canvas";

/** Satır/hücre stil token’ları — StudioStructureProperties ile uyumlu. */

export const PADDING_TOKENS: Record<string, string> = {
  none: "0",
  sm: "0.75rem",
  md: "1.5rem",
  lg: "2.5rem",
};

export const GAP_TOKENS: Record<string, string> = {
  none: "0",
  sm: "0.5rem",
  md: "1rem",
  lg: "1.75rem",
};

function token(map: Record<string, string>, value: string | undefined | null, fallback: string): string {
  if (!value) return map[fallback] ?? fallback;
  return map[value] ?? map[fallback] ?? fallback;
}

/** Satır görünüm stilleri (canvas board). */
export function rowChromeStyle(row: CanvasRow): CSSProperties {
  const style: CSSProperties = {};
  const bg = row.background?.trim();
  if (bg) style.background = bg;

  const pad = row.padding?.trim();
  if (pad) {
    style.paddingBlock = token(PADDING_TOKENS, pad, "md");
  }

  if (row.visibility === "hidden") {
    style.opacity = 0.45;
  }

  return style;
}

/** Satır grid gap + hizalama. */
export function rowGridStyle(row: CanvasRow): CSSProperties {
  const style: CSSProperties = {
    gridTemplateColumns: row.cells
      .map((c) => `minmax(0, ${c.span > 0 ? c.span : 12}fr)`)
      .join(" "),
  };

  const gap = row.gap?.trim();
  if (gap) {
    style.gap = token(GAP_TOKENS, gap, "md");
  }

  const align = row.align?.trim();
  if (align === "center") {
    style.justifyItems = "center";
    style.textAlign = "center";
  } else if (align === "right") {
    style.justifyItems = "end";
    style.textAlign = "right";
  } else if (align === "left") {
    style.justifyItems = "start";
    style.textAlign = "left";
  }

  return style;
}

/** Hücre içerik hizası. */
export function cellChromeStyle(cell: CanvasCell): CSSProperties {
  const align = cell.align?.trim();
  if (align === "center") return { textAlign: "center", alignItems: "center" };
  if (align === "right") return { textAlign: "right", alignItems: "flex-end" };
  if (align === "left") return { textAlign: "left", alignItems: "flex-start" };
  return {};
}

/** Properties rail için satır yapı config’i. */
export function rowStructureConfig(row: CanvasRow): Record<string, unknown> {
  return {
    gap: row.gap ?? "md",
    visibility: row.visibility ?? "visible",
    background: row.background ?? "",
    padding: row.padding ?? "md",
    align: row.align ?? "left",
  };
}

/** Properties rail için hücre yapı config’i. */
export function cellStructureConfig(cell: CanvasCell): Record<string, unknown> {
  return {
    span: cell.span > 0 ? cell.span : 12,
    align: cell.align ?? "left",
  };
}
